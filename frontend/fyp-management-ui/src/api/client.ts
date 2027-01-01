export interface ApiEnvelope<T> {
  data: T
  traceId: string
}

export interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  errors?: Record<string, string[]>
  traceId?: string
}

export interface SystemInfo {
  name: string
  version: string
  phase: string
  environment: string
  utcNow: string
  roles: string[]
}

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

export async function apiGet<T>(path: string, signal?: AbortSignal): Promise<ApiEnvelope<T>> {
  const normalizedPath = path.startsWith('/') ? path : `/${path}`
  const response = await fetch(`${getApiBaseUrl()}${normalizedPath}`, {
    method: 'GET',
    credentials: 'include',
    headers: {
      Accept: 'application/json',
    },
    signal,
  })

  if (!response.ok) {
    let problem: ProblemDetails | undefined
    try {
      problem = (await response.json()) as ProblemDetails
    } catch {
      problem = undefined
    }
    throw new ApiError(
      problem?.detail || problem?.title || `Request failed with HTTP ${response.status}.`,
      response.status,
      problem,
    )
  }

  return (await response.json()) as ApiEnvelope<T>
}

export function fetchSystemInfo(signal?: AbortSignal): Promise<ApiEnvelope<SystemInfo>> {
  return apiGet<SystemInfo>('/system/info', signal)
}
