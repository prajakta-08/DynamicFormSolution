export interface ValidationRules {
  required?: boolean;
  maxLength?: number;
  minLength?: number;
  numeric?: boolean;
  regex?: string;
  regexMessage?: string;
  min?: number;
  max?: number;
}

export interface FieldOption {
  value: string;
  label: string;
}

export interface FormFieldConfig {
  fieldKey: string;
  label: string;
  inputType: string;
  isRequired: boolean;
  defaultValue?: string;
  placeholder?: string;
  displayOrder: number;
  columnSpan: number;
  sectionTitle?: string;
  validation?: ValidationRules;
  options: FieldOption[];
}

export interface FormConfig {
  formId: number;
  formName: string;
  displayTitle: string;
  version: number;
  fields: FormFieldConfig[];
}

export interface FormSubmitResponse {
  success: boolean;
  message: string;
  submissionId?: number;
  errors?: Record<string, string[]>;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  username: string;
}
