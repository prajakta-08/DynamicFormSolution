import { useCallback, useMemo, useState } from 'react';
import type { FormConfig, FormFieldConfig } from '../types';
import { isFormValid, validateAll, validateField } from '../validation';

interface DynamicFormProps {
  config: FormConfig;
  onSubmit: (values: Record<string, string>) => Promise<void>;
}

function buildInitialValues(fields: FormFieldConfig[]): Record<string, string> {
  const values: Record<string, string> = {};
  for (const f of fields) {
    values[f.fieldKey] = f.defaultValue ?? '';
  }
  return values;
}

function groupBySection(fields: FormFieldConfig[]) {
  const sections: { title: string; fields: FormFieldConfig[] }[] = [];
  let currentTitle = '';
  for (const field of [...fields].sort((a, b) => a.displayOrder - b.displayOrder)) {
    const title = field.sectionTitle ?? '';
    if (sections.length === 0 || title !== currentTitle) {
      currentTitle = title;
      sections.push({ title, fields: [] });
    }
    sections[sections.length - 1].fields.push(field);
  }
  return sections;
}

export function DynamicForm({ config, onSubmit }: DynamicFormProps) {
  const fields = useMemo(
    () => [...config.fields].sort((a, b) => a.displayOrder - b.displayOrder),
    [config.fields]
  );

  const [values, setValues] = useState(() => buildInitialValues(fields));
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [touched, setTouched] = useState<Record<string, boolean>>({});
  const [submitting, setSubmitting] = useState(false);
  const [success, setSuccess] = useState<string | null>(null);

  const canSubmit = isFormValid(fields, values) && !submitting;
  const sections = groupBySection(fields);

  const handleChange = useCallback(
    (fieldKey: string, value: string) => {
      setValues((prev) => ({ ...prev, [fieldKey]: value }));
      setSuccess(null);
      const field = fields.find((f) => f.fieldKey === fieldKey);
      if (field) {
        const err = validateField(field, value);
        setErrors((prev) => {
          const next = { ...prev };
          if (err) next[fieldKey] = err;
          else delete next[fieldKey];
          return next;
        });
      }
    },
    [fields]
  );

  const handleBlur = useCallback(
    (fieldKey: string) => {
      setTouched((prev) => ({ ...prev, [fieldKey]: true }));
      const field = fields.find((f) => f.fieldKey === fieldKey);
      if (field) {
        const err = validateField(field, values[fieldKey] ?? '');
        setErrors((prev) => {
          const next = { ...prev };
          if (err) next[fieldKey] = err;
          else delete next[fieldKey];
          return next;
        });
      }
    },
    [fields, values]
  );

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const allErrors = validateAll(fields, values);
    setErrors(allErrors);
    setTouched(Object.fromEntries(fields.map((f) => [f.fieldKey, true])));
    if (Object.keys(allErrors).length > 0) return;

    setSubmitting(true);
    try {
      await onSubmit(values);
      setSuccess('Form submitted successfully.');
    } catch {
      setSuccess(null);
    } finally {
      setSubmitting(false);
    }
  };

  const renderField = (field: FormFieldConfig) => {
    const value = values[field.fieldKey] ?? '';
    const showError = touched[field.fieldKey] && errors[field.fieldKey];
    const inputId = `field-${field.fieldKey}`;
    const type = field.inputType.toLowerCase();

    const label = (
      <label htmlFor={inputId} className="field-label">
        {field.label}
        {(field.isRequired || field.validation?.required) && (
          <span className="required-star" aria-hidden="true">
            *
          </span>
        )}
      </label>
    );

    let control: React.ReactNode;

    if (type === 'dropdown') {
      control = (
        <select
          id={inputId}
          className={`field-input ${value ? 'filled' : ''}`}
          value={value}
          onChange={(e) => handleChange(field.fieldKey, e.target.value)}
          onBlur={() => handleBlur(field.fieldKey)}
          aria-invalid={!!showError}
          aria-describedby={showError ? `${inputId}-error` : undefined}
        >
          {!value && (
            <option value="" disabled>
              Select…
            </option>
          )}
          {field.options.map((opt) => (
            <option key={opt.value} value={opt.value}>
              {opt.label}
            </option>
          ))}
        </select>
      );
    } else if (type === 'textarea') {
      control = (
        <textarea
          id={inputId}
          className="field-input field-textarea"
          value={value}
          placeholder={field.placeholder}
          rows={3}
          onChange={(e) => handleChange(field.fieldKey, e.target.value)}
          onBlur={() => handleBlur(field.fieldKey)}
          aria-invalid={!!showError}
          aria-describedby={showError ? `${inputId}-error` : undefined}
        />
      );
    } else if (type === 'checkbox') {
      control = (
        <input
          id={inputId}
          type="checkbox"
          className="field-checkbox"
          checked={value === 'true' || value === 'on'}
          onChange={(e) => handleChange(field.fieldKey, e.target.checked ? 'true' : 'false')}
          onBlur={() => handleBlur(field.fieldKey)}
          aria-invalid={!!showError}
        />
      );
    } else {
      control = (
        <input
          id={inputId}
          type={type === 'number' ? 'number' : type === 'email' ? 'email' : 'text'}
          className={`field-input ${value ? 'filled' : ''}`}
          value={value}
          placeholder={field.placeholder}
          onChange={(e) => handleChange(field.fieldKey, e.target.value)}
          onBlur={() => handleBlur(field.fieldKey)}
          aria-invalid={!!showError}
          aria-describedby={showError ? `${inputId}-error` : undefined}
        />
      );
    }

    return (
      <div
        key={field.fieldKey}
        className="form-field"
        style={{ gridColumn: `span ${Math.min(field.columnSpan, 2)}` }}
      >
        {label}
        {control}
        {showError && (
          <span id={`${inputId}-error`} className="field-error" role="alert">
            {errors[field.fieldKey]}
          </span>
        )}
      </div>
    );
  };

  return (
    <form className="dynamic-form" onSubmit={handleSubmit} noValidate>
      {sections.map((section, idx) => (
        <div key={idx} className="form-section">
          {section.title && <h2 className="section-title">{section.title}</h2>}
          <div className="form-grid">{section.fields.map(renderField)}</div>
        </div>
      ))}

      {success && <p className="form-success">{success}</p>}

      <button type="submit" className="submit-btn" disabled={!canSubmit}>
        {submitting ? 'Submitting…' : 'Submit'}
      </button>
    </form>
  );
}
