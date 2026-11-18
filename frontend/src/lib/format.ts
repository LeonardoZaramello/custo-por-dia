const brl = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL'
});

const brlPrecise = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
  minimumFractionDigits: 2,
  maximumFractionDigits: 4
});

export function formatCurrency(value: number): string {
  if (!Number.isFinite(value)) return '—';
  if (value > 0 && value < 0.01) return brlPrecise.format(value);
  return brl.format(value);
}

export function formatCurrencyPrecise(value: number): string {
  if (!Number.isFinite(value)) return '—';
  if (value === 0) return brl.format(0);
  return brlPrecise.format(value);
}

export function formatMoneyInput(value: number): string {
  return value.toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  });
}

export function formatDateTime(iso: string): string {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return '—';

  return new Intl.DateTimeFormat('pt-BR', {
    dateStyle: 'short',
    timeStyle: 'short'
  }).format(date);
}

export function hoursLabel(hours: number): string {
  const value = Number.isInteger(hours) ? String(hours) : hours.toLocaleString('pt-BR');
  return `${value} ${hours === 1 ? 'hora' : 'horas'}`;
}

export function daysLabel(days: number): string {
  return `${days} ${days === 1 ? 'dia' : 'dias'}`;
}
