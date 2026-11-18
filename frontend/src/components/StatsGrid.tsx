import type { CalculationResult } from '../api/types';
import { formatCurrency, formatCurrencyPrecise } from '../lib/format';

interface StatsGridProps {
  result: CalculationResult | null;
}

export function StatsGrid({ result }: StatsGridProps) {
  return (
    <div className="stats">
      <div className="stat">
        <p className="stat-label">Por hora</p>
        <p className="stat-value">{result ? formatCurrency(result.hourlyValue) : '—'}</p>
      </div>

      <div className="stat">
        <p className="stat-label">Por minuto</p>
        <p className="stat-value">{result ? formatCurrency(result.perMinuteValue) : '—'}</p>
      </div>

      <div className="stat">
        <p className="stat-label">Por segundo</p>
        <p className="stat-value">
          {result ? formatCurrencyPrecise(result.perSecondValue) : '—'}
        </p>
      </div>

      <div className="stat">
        <p className="stat-label">Por semana</p>
        <p className="stat-value">{result ? formatCurrency(result.weeklyValue) : '—'}</p>
        <p className="stat-note">≈ {result?.weekDays ?? 5} dias</p>
      </div>
    </div>
  );
}
