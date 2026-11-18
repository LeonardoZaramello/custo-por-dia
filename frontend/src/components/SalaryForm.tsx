import type { FormState } from '../form';
import { formatMoneyInput } from '../lib/format';
import { clamp, parseMoney, parseNumber } from '../lib/parse';

interface SalaryFormProps {
  form: FormState;
  onChange: (field: keyof FormState, value: string) => void;
  onReset: () => void;
}

export function SalaryForm({ form, onChange, onReset }: SalaryFormProps) {
  const days = parseNumber(form.days, 22);

  const normalizeNumber = (
    field: 'days' | 'hours' | 'discount' | 'charges',
    min: number,
    max: number,
    fallback: number
  ) => {
    const value = clamp(parseNumber(form[field], fallback), min, max);
    onChange(field, String(value));
  };

  const normalizeSalary = () => {
    const value = Math.max(0, parseMoney(form.salary));
    onChange('salary', value > 0 ? formatMoneyInput(value) : '');
  };

  return (
    <form className="card form" onSubmit={(event) => event.preventDefault()} noValidate>
      <div className="field">
        <div className="field-label">
          <label htmlFor="salary">Salário mensal bruto</label>
          <span className="micro">R$</span>
        </div>
        <div className="money">
          <span className="prefix" aria-hidden="true">
            R$
          </span>
          <input
            id="salary"
            name="salary"
            type="text"
            inputMode="decimal"
            autoComplete="off"
            spellCheck={false}
            placeholder="3.500"
            value={form.salary}
            onChange={(event) => onChange('salary', event.target.value)}
            onBlur={normalizeSalary}
            onFocus={(event) => event.target.select()}
            aria-label="Salário mensal bruto em reais"
          />
        </div>
      </div>

      <div className="field">
        <div className="field-label">
          <span>Base de dias</span>
          <span className="micro">média</span>
        </div>
        <div className="segmented" role="group" aria-label="Base de dias por mês">
          <button
            type="button"
            onClick={() => onChange('days', '22')}
            aria-pressed={days === 22}
          >
            Dias úteis <span className="seg-num">22</span>
          </button>
          <button
            type="button"
            onClick={() => onChange('days', '30')}
            aria-pressed={days === 30}
          >
            Dias corridos <span className="seg-num">30</span>
          </button>
        </div>
      </div>

      <div className="pair field">
        <div className="field">
          <label htmlFor="days">Dias por mês</label>
          <input
            className="input"
            id="days"
            name="days"
            type="number"
            min="1"
            max="31"
            step="1"
            inputMode="numeric"
            value={form.days}
            onChange={(event) => onChange('days', event.target.value)}
            onBlur={() => normalizeNumber('days', 1, 31, 22)}
          />
        </div>

        <div className="field">
          <label htmlFor="hours">Horas por dia</label>
          <input
            className="input"
            id="hours"
            name="hours"
            type="number"
            min="0.5"
            max="24"
            step="0.5"
            inputMode="decimal"
            value={form.hours}
            onChange={(event) => onChange('hours', event.target.value)}
            onBlur={() => normalizeNumber('hours', 0.5, 24, 8)}
          />
        </div>
      </div>

      <details className="advanced">
        <summary>
          <span>
            Ajustes finos <span className="summary-hint">descontos e encargos</span>
          </span>
          <svg
            className="chev"
            width="16"
            height="16"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            aria-hidden="true"
          >
            <path d="m6 9 6 6 6-6" />
          </svg>
        </summary>

        <div className="advanced-body">
          <div className="pair">
            <div className="field">
              <label htmlFor="discount">Desconto no salário</label>
              <div className="input-suffix">
                <input
                  className="input"
                  id="discount"
                  name="discount"
                  type="number"
                  min="0"
                  max="100"
                  step="0.5"
                  inputMode="decimal"
                  value={form.discount}
                  onChange={(event) => onChange('discount', event.target.value)}
                  onBlur={() => normalizeNumber('discount', 0, 100, 0)}
                />
                <span>%</span>
              </div>
            </div>

            <div className="field">
              <label htmlFor="charges">Encargos da empresa</label>
              <div className="input-suffix">
                <input
                  className="input"
                  id="charges"
                  name="charges"
                  type="number"
                  min="0"
                  max="100"
                  step="0.5"
                  inputMode="decimal"
                  value={form.charges}
                  onChange={(event) => onChange('charges', event.target.value)}
                  onBlur={() => normalizeNumber('charges', 0, 100, 0)}
                />
                <span>%</span>
              </div>
            </div>
          </div>

          <p className="microcopy">
            Desconto: INSS, IRRF e outros. Encargos: FGTS, férias, 13º — o que a
            empresa paga além do salário.
          </p>
        </div>
      </details>

      <button type="button" className="reset" onClick={onReset}>
        <svg
          width="14"
          height="14"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="2"
          strokeLinecap="round"
          strokeLinejoin="round"
          aria-hidden="true"
        >
          <path d="M3 12a9 9 0 1 0 3-6.7L3 8" />
          <path d="M3 3v5h5" />
        </svg>
        Restaurar padrão
      </button>

      <p className="formula">Salário ÷ dias por mês ÷ horas por dia = valor da sua hora.</p>
    </form>
  );
}
