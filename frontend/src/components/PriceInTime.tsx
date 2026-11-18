import type { FormState } from '../form';
import { formatMoneyInput } from '../lib/format';
import { parseMoney } from '../lib/parse';
import { formatWorkTime } from '../lib/workTime';

interface PriceInTimeProps {
  form: FormState;
  onChange: (field: keyof FormState, value: string) => void;
  perMinute: number;
  netPerMinute: number;
  discountPercent: number;
  hoursPerDay: number;
}

export function PriceInTime({
  form,
  onChange,
  perMinute,
  netPerMinute,
  discountPercent,
  hoursPerDay
}: PriceInTimeProps) {
  const referencePerMinute = discountPercent > 0 ? netPerMinute : perMinute;
  const price = parseMoney(form.item);

  const result =
    price > 0 && referencePerMinute > 0
      ? formatWorkTime(price / referencePerMinute, hoursPerDay)
      : '—';

  const normalizeItem = () => {
    const value = Math.max(0, parseMoney(form.item));
    onChange('item', value > 0 ? formatMoneyInput(value) : '');
  };

  return (
    <div className="card price">
      <h2>Quanto custa em tempo?</h2>
      <p className="lead">Veja quantas horas do seu trabalho valem um item.</p>

      <div className="price-input-row">
        <div className="money compact">
          <span className="prefix" aria-hidden="true">
            R$
          </span>
          <input
            id="item"
            type="text"
            inputMode="decimal"
            autoComplete="off"
            spellCheck={false}
            value={form.item}
            onChange={(event) => onChange('item', event.target.value)}
            onBlur={normalizeItem}
            onFocus={(event) => event.target.select()}
            aria-label="Preço do item em reais"
          />
        </div>

        <span className="price-arrow" aria-hidden="true">
          →
        </span>

        <p className="price-result">
          <span className="approx">≈</span> {result}
        </p>
      </div>

      <div className="chips" aria-label="Sugestões de preço">
        <button type="button" className="chip" onClick={() => onChange('item', '8,00')}>
          Café · R$ 8
        </button>
        <button type="button" className="chip" onClick={() => onChange('item', '35,00')}>
          Almoço · R$ 35
        </button>
        <button type="button" className="chip" onClick={() => onChange('item', '450,00')}>
          Tênis · R$ 450
        </button>
      </div>

      <p className="price-hint">
        {discountPercent > 0
          ? 'Com base no seu valor líquido por minuto.'
          : 'Com base no seu valor bruto por minuto.'}
      </p>
    </div>
  );
}
