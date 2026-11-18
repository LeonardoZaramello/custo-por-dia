export function parseMoney(raw: string): number {
  if (!raw) return 0;

  let value = raw.trim();
  if (!value) return 0;

  const negative = value.startsWith('-');
  value = value.replace(/[^\d.,]/g, '');
  if (!value) return 0;

  if (value.includes(',')) {
    value = value.replace(/\./g, '').replace(',', '.');
  } else {
    const parts = value.split('.');
    if (parts.length > 2) {
      value = parts.join('');
    } else if (parts.length === 2 && parts[1].length === 3 && parts[0].length <= 3) {
      value = parts[0] + parts[1];
    }
  }

  const parsed = Number.parseFloat(value);
  if (!Number.isFinite(parsed)) return 0;

  return negative ? -parsed : parsed;
}

export function parseNumber(raw: string, fallback: number): number {
  const normalized = raw.trim().replace(',', '.');
  if (!normalized) return fallback;

  const parsed = Number.parseFloat(normalized);
  return Number.isFinite(parsed) ? parsed : fallback;
}

export function clamp(value: number, min: number, max: number): number {
  return Math.min(max, Math.max(min, value));
}
