import type { Simulation } from '../api/types';
import { formatCurrency, formatDateTime } from '../lib/format';

interface HistoryFeedback {
  message: string;
  tone: 'success' | 'error';
}

interface HistoryPanelProps {
  items: Simulation[];
  loading: boolean;
  error: string | null;
  feedback: HistoryFeedback | null;
  onRefresh: () => void;
  onLoad: (simulation: Simulation) => void;
  onDelete: (id: string) => void;
}

export function HistoryPanel({
  items,
  loading,
  error,
  feedback,
  onRefresh,
  onLoad,
  onDelete
}: HistoryPanelProps) {
  const countLabel =
    items.length === 0
      ? 'nenhuma ainda'
      : `${items.length} ${items.length === 1 ? 'simulação' : 'simulações'}`;

  const emptyMessage = loading
    ? 'Carregando histórico…'
    : error
      ? 'O histórico não pôde ser carregado.'
      : 'Nenhuma simulação salva ainda.';

  return (
    <section className="card history" aria-labelledby="history-title">
      <div className="history-head">
        <div>
          <h2 id="history-title">Histórico de simulações</h2>
          <p className="history-sub">Salvo no MySQL · {countLabel}</p>
        </div>

        <button
          type="button"
          className="ghost-btn"
          onClick={onRefresh}
          disabled={loading}
        >
          {loading ? 'Atualizando…' : 'Atualizar'}
        </button>
      </div>

      {error ? (
        <p className="history-message error" role="alert">
          {error}
        </p>
      ) : null}

      {feedback ? (
        <p className={`history-message ${feedback.tone}`} role="status">
          {feedback.message}
        </p>
      ) : null}

      {items.length === 0 ? (
        <div className="history-empty">
          <p>{emptyMessage}</p>
          {!loading && !error ? (
            <p>Ajuste os valores e clique em “Salvar simulação”.</p>
          ) : null}
        </div>
      ) : (
        <div className="history-list">
          {items.map((item) => (
            <article className="history-item" key={item.id}>
              <div className="history-main">
                <p className="history-label" title={item.label}>
                  {item.label}
                </p>
                <p className="history-meta">
                  {formatDateTime(item.createdAtUtc)} ·{' '}
                  {item.inputs.workingDaysPerMonth} dias ·{' '}
                  {item.inputs.hoursPerDay.toLocaleString('pt-BR')} h/dia
                </p>
              </div>

              <div className="history-value">
                <strong>{formatCurrency(item.result.dailyValue)}</strong>
                <span>por dia</span>
              </div>

              <div className="history-actions">
                <button
                  type="button"
                  className="ghost-btn"
                  onClick={() => onLoad(item)}
                >
                  Carregar
                </button>
                <button
                  type="button"
                  className="ghost-btn danger"
                  onClick={() => onDelete(item.id)}
                  aria-label={`Excluir simulação ${item.label}`}
                >
                  Excluir
                </button>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  );
}
