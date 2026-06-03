import type { FormFieldConfig } from './types';

export function validateField(field: FormFieldConfig, value: string): string | null {
  const rules = field.validation;
  const required = field.isRequired || rules?.required;

  if (required && !value.trim()) {
    return `${field.label} is required.`;
  }

  if (!value.trim()) return null;

  if (rules?.maxLength && value.length > rules.maxLength) {
    return `${field.label} must be at most ${rules.maxLength} characters.`;
  }

  if (rules?.minLength && value.length < rules.minLength) {
    return `${field.label} must be at least ${rules.minLength} characters.`;
  }

  if (rules?.numeric || field.inputType === 'number') {
    if (!/^-?\d+(\.\d+)?$/.test(value)) {
      return `${field.label} must be a valid number.`;
    }
  }

  if (rules?.regex) {
    try {
      const re = new RegExp(rules.regex);
      if (!re.test(value)) {
        return rules.regexMessage ?? `${field.label} format is invalid.`;
      }
    } catch {
      return `${field.label} has an invalid validation pattern.`;
    }
  }

  if (field.inputType === 'dropdown' && field.options.length > 0) {
    const allowed = field.options.map((o) => o.value);
    if (!allowed.includes(value)) {
      return `${field.label} has an invalid selection.`;
    }
  }

  return null;
}

export function validateAll(
  fields: FormFieldConfig[],
  values: Record<string, string>
): Record<string, string> {
  const errors: Record<string, string> = {};
  for (const field of fields) {
    const msg = validateField(field, values[field.fieldKey] ?? '');
    if (msg) errors[field.fieldKey] = msg;
  }
  return errors;
}

export function isFormValid(fields: FormFieldConfig[], values: Record<string, string>): boolean {
  return Object.keys(validateAll(fields, values)).length === 0;
}
