import http from 'k6/http';
import { check, sleep } from 'k6';

const baseUrl = __ENV.BASE_URL || 'http://127.0.0.1:5262';

export const options = {
  vus: 1,
  duration: '15s',
  thresholds: {
    checks: ['rate==1'],
    http_req_failed: ['rate==0'],
  },
};

export default function () {
  const response = http.post(
    `${baseUrl}/graphql`,
    JSON.stringify({
      query: `query Smoke {
        rootComments {
          items { id userName }
          hasNextPage
        }
      }`,
    }),
    { headers: { 'Content-Type': 'application/json' } },
  );

  let body = null;
  try {
    body = response.json();
  } catch {
    // Не-JSON ответ тоже должен провалить проверку.
  }

  check(response, {
    'HTTP 200': result => result.status === 200,
    'GraphQL returned a page without errors': () =>
      !body?.errors?.length &&
      Array.isArray(body?.data?.rootComments?.items) &&
      typeof body?.data?.rootComments?.hasNextPage === 'boolean',
  });

  sleep(1);
}