import http from 'k6/http';
import exec from 'k6/execution';
import { check } from 'k6';

const baseUrl = __ENV.BASE_URL || 'http://127.0.0.1:5262';
const targetP95 = Number(__ENV.P95_MS || 500);

const operations = [
  { name: 'lifo', page: 1, sort: 'CREATED_AT_DESCENDING' },
  { name: 'username', page: 1, sort: 'USER_NAME_ASCENDING' },
  { name: 'email', page: 1, sort: 'EMAIL_ASCENDING' },
  { name: 'deep_page', page: 30000, sort: 'CREATED_AT_DESCENDING' },
  { name: 'replies' },
];

export const options = {
  scenarios: {
    read_comments: {
      executor: 'constant-arrival-rate',
      rate: Number(__ENV.RATE || 12),
      timeUnit: '1s',
      duration: __ENV.DURATION || '1m',
      preAllocatedVUs: Number(__ENV.PRE_ALLOCATED_VUS || 20),
      maxVUs: 100,
    },
  },
  thresholds: {
    checks: ['rate==1'],
    http_req_failed: ['rate<0.01'],
    dropped_iterations: ['count==0'],
    ...Object.fromEntries(operations.map(({ name }) => [
      `http_req_duration{operation:${name}}`,
      [`p(95)<${targetP95}`],
    ])),
  },
};

const rootQuery = `
  query RootComments($page: Int!, $sort: CommentSort!) {
    rootComments(page: $page, sort: $sort) {
      items { id userName email createdAt text attachmentIds }
      hasNextPage
    }
  }
`;

const repliesQuery = `
  query Replies($parentId: Long!) {
    replies(parentId: $parentId, page: 1) {
      items { id userName email createdAt text attachmentIds }
      hasNextPage
    }
  }
`;

export default function () {
  const iteration = exec.scenario.iterationInTest;
  const slot = iteration % 10;

  // 60% LIFO, по 10% на каждый из остальных сценариев.
  const operation = operations[slot < 6 ? 0 : slot - 5];
  const isReply = operation.name === 'replies';

  const variables = isReply
    ? { parentId: 1 + (Math.floor(iteration / 10) % 10000) }
    : { page: operation.page, sort: operation.sort };

  const response = http.post(
    `${baseUrl}/graphql`,
    JSON.stringify({ query: isReply ? repliesQuery : rootQuery, variables }),
    {
      headers: { 'Content-Type': 'application/json' },
      tags: { operation: operation.name },
    },
  );

  let body;
  try {
    body = response.json();
  } catch {
    body = null;
  }

  const result = isReply ? body?.data?.replies : body?.data?.rootComments;

  check(response, {
    'HTTP 200': result => result.status === 200,
    'GraphQL returned expected page': () =>
      !body?.errors?.length &&
      Array.isArray(result?.items) &&
      result.items.length === (isReply ? 10 : 25) &&
      result.hasNextPage === !isReply,
  }, { operation: operation.name });
}