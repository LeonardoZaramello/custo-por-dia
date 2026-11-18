import { describe, expect, it } from 'vitest';
import { formatCurrency, formatCurrencyPrecise, formatMoneyInput } from './format';
import { clamp, parseMoney, parseNumber } from './parse';
import { formatWorkTime } from './workTime';

describe('parseMoney', () => {
  it('interpreta o formato brasileiro completo', () => {
    expect(parseMoney('R$ 3.500,00')).toBe(3500);
    expect(parseMoney('1.234,56')).toBe(1234.56);
  });

  it('interpreta ponto como separador de milhar quando faz sentido', () => {
    expect(parseMoney('3.500')).toBe(3500);
  });

  it('interpreta ponto como separador decimal em valores simples', () => {
    expect(parseMoney('3500.50')).toBe(3500.5);
    expect(parseMoney('3.5')).toBe(3.5);
  });

  it('retorna zero para entrada vazia ou inválida', () => {
    expect(parseMoney('')).toBe(0);
    expect(parseMoney('abc')).toBe(0);
  });
});

describe('parseNumber e clamp', () => {
  it('aceita vírgula decimal', () => {
    expect(parseNumber('7,5', 8)).toBe(7.5);
    expect(parseNumber('', 8)).toBe(8);
  });

  it('limita valores ao intervalo', () => {
    expect(clamp(99, 1, 31)).toBe(31);
    expect(clamp(0, 1, 31)).toBe(1);
    expect(clamp(12, 1, 31)).toBe(12);
  });
});

describe('formatação monetária', () => {
  it('formata reais com duas casas', () => {
    expect(formatCurrency(159.090909)).toContain('159,09');
    expect(formatCurrency(0)).toContain('0,00');
  });

  it('usa mais casas para valores muito pequenos', () => {
    expect(formatCurrencyPrecise(0.005524)).toContain('0,0055');
  });

  it('formata o valor do campo com separador de milhar', () => {
    expect(formatMoneyInput(3500)).toBe('3.500,00');
    expect(formatMoneyInput(100)).toBe('100,00');
  });
});

describe('formatWorkTime', () => {
  it('calcula horas e minutos do exemplo padrão', () => {
    expect(formatWorkTime(100 / 0.331439, 8)).toBe('5 h e 2 min de trabalho');
  });

  it('calcula dias quando passa da jornada diária', () => {
    expect(formatWorkTime(830, 8)).toBe('1 dia e 5 h de trabalho');
  });

  it('trata valores pequenos e zero', () => {
    expect(formatWorkTime(0, 8)).toBe('—');
    expect(formatWorkTime(0.5, 8)).toBe('menos de 1 minuto de trabalho');
    expect(formatWorkTime(30, 8)).toBe('30 min de trabalho');
    expect(formatWorkTime(90, 8)).toBe('1 h e 30 min de trabalho');
  });
});
