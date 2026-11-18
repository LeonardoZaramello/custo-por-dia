export interface CalculationInputs {
  grossMonthlySalary: number;
  workingDaysPerMonth: number;
  hoursPerDay: number;
  discountPercent: number;
  employerChargesPercent: number;
}

export interface CalculationResult {
  dailyValue: number;
  hourlyValue: number;
  perMinuteValue: number;
  perSecondValue: number;
  weeklyValue: number;
  weekDays: number;
  netMonthlySalary: number;
  netDailyValue: number;
  netHourlyValue: number;
  netPerMinuteValue: number;
  employerMonthlyCost: number;
  employerDailyCost: number;
}

export interface SimulationInputs extends CalculationInputs {
  itemPrice: number | null;
}

export interface Simulation {
  id: string;
  label: string;
  createdAtUtc: string;
  inputs: SimulationInputs;
  result: CalculationResult;
}

export interface SaveSimulationPayload extends CalculationInputs {
  label?: string | null;
  itemPrice?: number | null;
}

export interface AuthUser {
  id: string;
  name: string;
  email: string;
}

export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  user: AuthUser;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterPayload extends LoginPayload {
  name: string;
}
