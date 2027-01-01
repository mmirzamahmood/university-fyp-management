import type { ApiEnvelope, ProblemDetails, SystemInfo } from './types'

export type { ApiEnvelope, ProblemDetails, SystemInfo }

const DEFAULT_API_BASE_URL = 'http://localhost:5080/api/v1'

export function getApiBaseUrl(): string {
  const configured = import.meta.env.VITE_API_BASE_URL as string | undefined
  return (configured && configured.trim().length > 0 ? configured : DEFAULT_API_BASE_URL).replace(
    /\/+$/,
    '',
  )
}

export class ApiError extends Error {
  readonly status: number
  readonly problem?: ProblemDetails

  constructor(message: string, status: number, problem?: ProblemDetails) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }
}

function readCookie(name: string): string | null {
  const match = document.cookie
    .split('; ')
    .find((row) => row.startsWith(`${name}=`))
  return match ? decodeURIComponent(match.slice(name.length + 1)) : null
}

async function parseError(response: Response): Promise<ApiError> {
  let problem: ProblemDetails | undefined
  try {
    problem = (await response.json()) as ProblemDetails
  } catch {
    problem = undefined
  }
  const detail =
    problem?.detail ||
    (problem?.errors ? Object.values(problem.errors).flat().join(' ') : undefined) ||
    problem?.title ||
    `Request failed with HTTP ${response.status}.`
  return new ApiError(detail, response.status, problem)
}

async function request<T>(
  method: string,
  path: string,
  body?: unknown,
  signal?: AbortSignal,
): Promise<T> {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`
  const headers: Record<string, string> = { Accept: 'application/json' }

  const isUnsafe = method !== 'GET' && method !== 'HEAD'
  if (isUnsafe) {
    const xsrf = readCookie('XSRF-TOKEN')
    if (xsrf) {
      headers['X-XSRF-TOKEN'] = xsrf
    }
  }

  let fetchBody: BodyInit | undefined
  if (body instanceof FormData) {
    fetchBody = body
  } else if (body !== undefined) {
    headers['Content-Type'] = 'application/json'
    fetchBody = JSON.stringify(body)
  }

  const response = await fetch(`${getApiBaseUrl()}${normalizedPath}`, {
    method,
    credentials: 'include',
    headers,
    body: fetchBody,
    signal,
  })

  if (!response.ok) {
    throw await parseError(response)
  }

  return (await response.json()) as T
}

export function apiGet<T>(path: string, signal?: AbortSignal): Promise<ApiEnvelope<T>> {
  return request<ApiEnvelope<T>>('GET', path, undefined, signal)
}

export function apiGetRaw<T>(path: string, signal?: AbortSignal): Promise<T> {
  return request<T>('GET', path, undefined, signal)
}

export function apiPost<T>(path: string, body?: unknown): Promise<ApiEnvelope<T>> {
  return request<ApiEnvelope<T>>('POST', path, body)
}

export function apiPut<T>(path: string, body?: unknown): Promise<ApiEnvelope<T>> {
  return request<ApiEnvelope<T>>('PUT', path, body)
}

export function apiPatch<T>(path: string, body?: unknown): Promise<ApiEnvelope<T>> {
  return request<ApiEnvelope<T>>('PATCH', path, body)
}

export function apiDelete<T>(path: string): Promise<ApiEnvelope<T>> {
  return request<ApiEnvelope<T>>('DELETE', path)
}

export async function apiDownloadCsv(path: string, filename: string): Promise<void> {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`
  const response = await fetch(`${getApiBaseUrl()}${normalizedPath}`, {
    method: 'GET',
    credentials: 'include',
    headers: { Accept: 'text/csv' },
  })
  if (!response.ok) {
    throw await parseError(response)
  }
  const blob = await response.blob()
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = filename
  document.body.appendChild(a)
  a.click()
  a.remove()
  URL.revokeObjectURL(url)
}

export function fetchSystemInfo(signal?: AbortSignal): Promise<ApiEnvelope<SystemInfo>> {
  return apiGet<SystemInfo>('/system/info', signal)
}
