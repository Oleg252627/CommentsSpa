\set ON_ERROR_STOP on

BEGIN;

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM public.comments) THEN
        RAISE EXCEPTION 'Seed requires an empty comments table';
    END IF;
END
$$;

INSERT INTO public.comments
    ("Id", "ParentId", "UserName", "Email", "Text", "CreatedAt")
SELECT
    n,
    NULL,
    'User' || n,
    'user' || n || '@example.com',
    'Load test comment ' || n,
    TIMESTAMPTZ '2026-01-01 00:00:00+00' + n * INTERVAL '1 second'
FROM generate_series(1, 900000) AS series(n);

INSERT INTO public.comments
    ("Id", "ParentId", "UserName", "Email", "Text", "CreatedAt")
SELECT
    900000 + n,
    1 + (n - 1) / 10,
    'ReplyUser' || n,
    'reply' || n || '@example.com',
    'Load test reply ' || n,
    TIMESTAMPTZ '2026-01-01 00:00:00+00'
        + (900000 + n) * INTERVAL '1 second'
FROM generate_series(1, 100000) AS series(n);

SELECT setval(pg_get_serial_sequence('public.comments', 'Id'), 1000000);

COMMIT;

ANALYZE public.comments;

SELECT
    count(*) AS total,
    count(*) FILTER (WHERE "ParentId" IS NULL) AS roots,
    count(*) FILTER (WHERE "ParentId" IS NOT NULL) AS replies
FROM public.comments;