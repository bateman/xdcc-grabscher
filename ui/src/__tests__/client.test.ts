import { afterEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError, query } from 'Api/client';

function mockFetch(status: number, body?: unknown) {
  const fetchMock = vi.fn(async (_url: string, _init?: RequestInit) =>
    new Response(body === undefined ? null : JSON.stringify(body), {
      status,
      headers: { 'Content-Type': 'application/json' },
    })
  );
  vi.stubGlobal('fetch', fetchMock);
  return fetchMock;
}

afterEach(() => vi.unstubAllGlobals());

describe('api', () => {
  it('sends the CSRF header on reads too', async () => {
    const fetchMock = mockFetch(200, []);
    await api('GET', '/release?term=x');
    const init = fetchMock.mock.calls[0][1]!;
    expect(init.headers).toHaveProperty('X-Requested-With', 'XDCCGetarr');
    expect(init.credentials).toBe('same-origin');
  });

  it('sends the CSRF header and JSON on changes', async () => {
    const fetchMock = mockFetch(200, {});
    await api('PUT', '/servers/1', { enabled: false });
    const [url, init] = fetchMock.mock.calls[0] as unknown as [string, RequestInit];
    expect(url).toBe('/api/v1/servers/1');
    expect(init.headers).toMatchObject({
      'X-Requested-With': 'XDCCGetarr',
      'Content-Type': 'application/json',
    });
    expect(init.body).toBe('{"enabled":false}');
  });

  it('returns undefined on 204', async () => {
    mockFetch(204);
    await expect(api('POST', '/logout')).resolves.toBeUndefined();
  });

  it('throws ApiError with the server message', async () => {
    mockFetch(400, { message: 'port out of range' });
    const error = (await api('POST', '/servers', {}).catch((e: unknown) => e)) as ApiError;
    expect(error).toBeInstanceOf(ApiError);
    expect(error.status).toBe(400);
    expect(error.message).toBe('port out of range');
  });
});

describe('query', () => {
  it('drops empty values and encodes the rest', () => {
    expect(query({ term: 'a b&c', page: 2, bot: undefined, size: '' })).toBe(
      '?term=a+b%26c&page=2'
    );
    expect(query({})).toBe('');
  });
});
