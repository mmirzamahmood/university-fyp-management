export type BadgeTone = 'ok' | 'warn' | 'error' | 'info'

interface StatusBadgeProps {
  tone: BadgeTone
  label: string
}

const SYMBOLS: Record<BadgeTone, string> = {
  ok: '●',
  warn: '▲',
  error: '■',
  info: '◆',
}

export function StatusBadge({ tone, label }: StatusBadgeProps) {
  return (
    <span className={`status-badge status-badge--${tone}`}>
      <span aria-hidden="true">{SYMBOLS[tone]}</span>
      <span>{label}</span>
    </span>
  )
}
