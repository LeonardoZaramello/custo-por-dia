import { useEffect, useMemo, useState } from 'react';
import { ApiError, saveSimulation } from './api/client';
import type { AuthUser, Simulation } from './api/types';
import { AuthProvider, useAuth } from './auth';
import { AuthPage } from './components/AuthPage';
import { ErrorBanner } from './components/ErrorBanner';
import { Header } from './components/Header';
import { HistoryPanel } from './components/HistoryPanel';
import { PriceInTime } from './components/PriceInTime';
import { ResultHero } from './components/ResultHero';
import { SalaryForm } from './components/SalaryForm';
import { StatsGrid } from './components/StatsGrid';
import { useCalculation } from './hooks/useCalculation';
import { useSimulations } from './hooks/useSimulations';
import { useTheme } from './hooks/useTheme';
import {
  DEFAULT_FORM,
  formFromSimulation,
  itemPriceFromForm,
  loadForm,
  persistForm,
  toInputs,
  type FormState
} from './form';

interface Feedback {
  message: string;
  tone: 'success' | 'error';
}

interface CalculatorAppProps {
  user: AuthUser;
  theme: 'light' | 'dark';
  onToggleTheme: () => void;
  onLogout: () => void;
}

function Splash() {
  return (
    <div className="splash" role="status">
      <div className="splash-brand">
        <span className="brand-mark" aria-hidden="true">
          R$
        </span>
        <span>
          custo<span className="slash">/</span>dia
        </span>
      </div>
      <p>Carregando sua conta…</p>
    </div>
  );
}

function CalculatorApp({ user, theme, onToggleTheme, onLogout }: CalculatorAppProps) {
  const [form, setForm] = useState<FormState>(() => loadForm());
  const inputs = useMemo(() => toInputs(form), [form]);
  const { data: result, loading, error, retry } = useCalculation(inputs);
  const {
    items,
    loading: historyLoading,
    error: historyError,
    refresh,
    remove
  } = useSimulations();

  const [saving, setSaving] = useState(false);
  const [saveFeedback, setSaveFeedback] = useState<Feedback | null>(null);
  const [historyFeedback, setHistoryFeedback] = useState<Feedback | null>(null);

  useEffect(() => {
    persistForm(form);
  }, [form]);

  const updateForm = (field: keyof FormState, value: string) => {
    setForm((current) => ({ ...current, [field]: value }));
    setSaveFeedback(null);
  };

  const handleReset = () => {
    setForm({ ...DEFAULT_FORM });
    setSaveFeedback(null);
  };

  const handleSave = async () => {
    if (!result) return;

    setSaving(true);
    setSaveFeedback(null);

    try {
      const timestamp = new Intl.DateTimeFormat('pt-BR', {
        dateStyle: 'short',
        timeStyle: 'short'
      }).format(new Date());

      await saveSimulation({
        ...inputs,
        itemPrice: itemPriceFromForm(form),
        label: `Simulação de ${timestamp}`
      });

      setSaveFeedback({ message: 'Simulação salva no histórico.', tone: 'success' });
      setHistoryFeedback({ message: 'Nova simulação adicionada.', tone: 'success' });
      await refresh();
    } catch (err) {
      const message =
        err instanceof ApiError ? err.message : 'Não foi possível salvar a simulação.';
      setSaveFeedback({ message, tone: 'error' });
    } finally {
      setSaving(false);
    }
  };

  const handleLoad = (simulation: Simulation) => {
    setForm(formFromSimulation(simulation.inputs));
    setSaveFeedback(null);
    setHistoryFeedback({
      message: `“${simulation.label}” carregada no formulário.`,
      tone: 'success'
    });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm('Excluir esta simulação do histórico?')) return;

    try {
      await remove(id);
      setHistoryFeedback({ message: 'Simulação removida.', tone: 'success' });
    } catch (err) {
      const message =
        err instanceof ApiError ? err.message : 'Não foi possível excluir a simulação.';
      setHistoryFeedback({ message, tone: 'error' });
    }
  };

  return (
    <div className="wrap">
      <Header
        theme={theme}
        onToggleTheme={onToggleTheme}
        user={user}
        onLogout={onLogout}
      />

      <section className="intro">
        <h1>
          Quanto custa o <span className="accent">seu dia</span>?
        </h1>
        <p>
          Seu salário traduzido em dias, horas e minutos. Ajuste os números e descubra o
          valor real do seu tempo.
        </p>
      </section>

      <main className="layout">
        <SalaryForm form={form} onChange={updateForm} onReset={handleReset} />

        <section className="results" aria-label="Resultados do cálculo">
          {error ? <ErrorBanner message={error} onRetry={retry} /> : null}

          <ResultHero
            result={result}
            inputs={inputs}
            loading={loading}
            saving={saving}
            feedback={saveFeedback}
            onSave={handleSave}
          />

          <StatsGrid result={result} />

          <PriceInTime
            form={form}
            onChange={updateForm}
            perMinute={result?.perMinuteValue ?? 0}
            netPerMinute={result?.netPerMinuteValue ?? 0}
            discountPercent={inputs.discountPercent}
            hoursPerDay={inputs.hoursPerDay}
          />
        </section>
      </main>

      <HistoryPanel
        items={items}
        loading={historyLoading}
        error={historyError}
        feedback={historyFeedback}
        onRefresh={refresh}
        onLoad={handleLoad}
        onDelete={handleDelete}
      />

      <footer className="foot">
        <span>Histórico por usuário · MySQL.</span>
        <span>Feito para decisões mais conscientes.</span>
      </footer>
    </div>
  );
}

function AppContent() {
  const { user, loading, logout } = useAuth();
  const { theme, toggle } = useTheme();

  if (loading) {
    return <Splash />;
  }

  if (!user) {
    return <AuthPage theme={theme} onToggleTheme={toggle} />;
  }

  return (
    <CalculatorApp
      user={user}
      theme={theme}
      onToggleTheme={toggle}
      onLogout={logout}
    />
  );
}

function App() {
  return (
    <AuthProvider>
      <AppContent />
    </AuthProvider>
  );
}

export default App;
