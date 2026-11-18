export function formatWorkTime(totalMinutes: number, hoursPerDay: number): string {
  if (!Number.isFinite(totalMinutes) || totalMinutes <= 0) return '—';
  if (totalMinutes < 1) return 'menos de 1 minuto de trabalho';

  const minutesPerDay = hoursPerDay * 60;

  if (totalMinutes >= minutesPerDay) {
    const days = Math.floor(totalMinutes / minutesPerDay);
    const rest = totalMinutes - days * minutesPerDay;
    const hours = Math.floor(rest / 60);

    return `${days} ${days === 1 ? 'dia' : 'dias'}${
      hours > 0 ? ` e ${hours} h` : ''
    } de trabalho`;
  }

  if (totalMinutes >= 60) {
    const hours = Math.floor(totalMinutes / 60);
    const minutes = Math.round(totalMinutes % 60);

    if (minutes === 60) return `${hours + 1} h de trabalho`;

    return `${hours} h${minutes > 0 ? ` e ${minutes} min` : ''} de trabalho`;
  }

  return `${Math.max(1, Math.round(totalMinutes))} min de trabalho`;
}
