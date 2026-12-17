import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function mascararTelefone(valor: string): string {
  const digitos = valor.replace(/\D/g, '').slice(0, 11);
  if (digitos.length <= 2) return digitos;

  const ddd = digitos.slice(0, 2);
  const numero = digitos.slice(2);
  if (numero.length <= 5) return `(${ddd}) ${numero}`;
  return `(${ddd}) ${numero.slice(0, 5)}-${numero.slice(5)}`;
}

export function validarTelefoneBrasileiro(
  control: AbstractControl,
): ValidationErrors | null {
  const digitos = String(control.value ?? '').replace(/\D/g, '');
  return digitos.length === 0 || digitos.length === 11
    ? null
    : { telefone: true };
}

export function normalizarTelefone(valor: string): string {
  return valor.replace(/\D/g, '');
}
