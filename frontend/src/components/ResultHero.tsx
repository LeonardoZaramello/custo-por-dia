import type { CalculationInputs, CalculationResult } from '../api/types';
import { daysLabel, formatCurrency, hoursLabel } from '../lib/format';

export interface SaveFeedback {
  message: string;
  tone: 'success' | 'error';
}

interface ResultHeroProps {
  result: CalculationResult | null;
  inputs: CalculationInputs;
  loading: boolean;
  saving: boolean;
  feedback: SaveFeedback | null;
  onSave: () => void;
}

export function ResultHero({
  result,
  inputs,
  loading,
  saving,
  feedback,
  onSave
}: ResultHeroProps) {
  const hasNotes = inputs.discountPercent > 0 || inputs.employerChargesPercent > 0;

  return (
    <div className="hero">
      <p className="hero-label">
        Seu dia custa
        {loading && result ? <span className="hero-updating">atualizando…</span> : null}
      </p>

      <p className={`hero-value${loading && !result ? ' is-loading' : ''}`} aria-live="polite">
        {result ? formatCurrency(result.dailyValue) : '—'}
      </p>

      <p className="hero-sub">
        Considerando {daysLabel(inputs.workingDaysPerMonth)} por mês e{' '}
        {hoursLabel(inputs.hoursPerDay)} por dia.
      </p>

      {hasNotes ? (
        <div className="hero-notes">
          {inputs.discountPercent > 0 ? (
            <p className="note">
              No bolso:{' '}
              <strong>
                {result ? formatCurrency(result.netDailyValue) : '—'}
              </strong>{' '}
              por dia
            </p>
          ) : null}

          {inputs.employerChargesPercent > 0 ? (
            <p className="note">
              Para a empresa:{' '}
              <strong>
                {result ? formatCurrency(result.employerDailyCost) : '—'}
              </strong>{' '}
              por dia
            </p>
          ) : null}
        </div>
      ) : null}

      <div className="hero-actions">
        <button
          type="button"
          className="save-btn"
          onClick={onSave}
          disabled={saving || !result}
        >
          {saving ? 'Salvando…' : 'Salvar simulação'}
        </button>

        {feedback ? (
          <span className={`save-feedback ${feedback.tone}`} role="status">
            {feedback.message}
          </span>
        ) : null}
      </div>
    </div>
  );
}
