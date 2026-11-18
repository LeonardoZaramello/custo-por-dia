import type { CalculationInputs, SimulationInputs } from './api/types';
import { formatMoneyInput } from './lib/format';
import { clamp, parseMoney, parseNumber } from './lib/parse';

export interface FormState {
  salary: string;
  days: string;
  hours: string;
  discount: string;
  charges: string;
  item: string;
}

export const DEFAULT_FORM: FormState = {
  salary: '3.500,00',
  days: '22',
  hours: '8',
  discount: '0',
  charges: '0',
  item: '100,00'
};

const STORAGE_KEY = 'custo-dia:formulario';

function stringOr(value: unknown, fallback: string): string {
  return typeof value === 'string' ? value : fallback;
}

export function loadForm(): FormState {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) return { ...DEFAULT_FORM };

    const data = JSON.parse(raw) as Partial<FormState>;

    return {
      salary: stringOr(data.salary, DEFAULT_FORM.salary),
      days: stringOr(data.days, DEFAULT_FORM.days),
      hours: stringOr(data.hours, DEFAULT_FORM.hours),
      discount: stringOr(data.discount, DEFAULT_FORM.discount),
      charges: stringOr(data.charges, DEFAULT_FORM.charges),
      item: stringOr(data.item, DEFAULT_FORM.item)
    };
  } catch {
    return { ...DEFAULT_FORM };
  }
}

export function persistForm(form: FormState): void {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(form));
  } catch {
    // O app continua funcionando mesmo sem armazenamento local.
  }
}

export function toInputs(form: FormState): CalculationInputs {
  return {
    grossMonthlySalary: Math.max(0, parseMoney(form.salary)),
    workingDaysPerMonth: clamp(Math.round(parseNumber(form.days, 22)), 1, 31),
    hoursPerDay: clamp(parseNumber(form.hours, 8), 0.5, 24),
    discountPercent: clamp(parseNumber(form.discount, 0), 0, 100),
    employerChargesPercent: clamp(parseNumber(form.charges, 0), 0, 100)
  };
}

export function itemPriceFromForm(form: FormState): number {
  return Math.max(0, parseMoney(form.item));
}

export function formFromSimulation(inputs: SimulationInputs): FormState {
  return {
    salary: formatMoneyInput(inputs.grossMonthlySalary),
    days: String(inputs.workingDaysPerMonth),
    hours: String(inputs.hoursPerDay),
    discount: String(inputs.discountPercent),
    charges: String(inputs.employerChargesPercent),
    item: inputs.itemPrice === null ? '' : formatMoneyInput(inputs.itemPrice)
  };
}
