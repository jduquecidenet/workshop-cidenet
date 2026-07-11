export type StrengthLabel = "Débil" | "Medio" | "Seguro" | "Muy seguro";

/// Refleja la política del backend: cuenta clases de caracteres (minús/mayús/dígito/símbolo).
export function passwordStrength(password: string): { label: StrengthLabel; acceptable: boolean } {
  const classes =
    (/[a-z]/.test(password) ? 1 : 0) +
    (/[A-Z]/.test(password) ? 1 : 0) +
    (/[0-9]/.test(password) ? 1 : 0) +
    (/[^A-Za-z0-9]/.test(password) ? 1 : 0);

  const longEnough = password.length >= 8;
  let label: StrengthLabel;
  if (classes >= 4) label = "Muy seguro";
  else if (classes === 3) label = "Seguro";
  else if (classes === 2) label = "Medio";
  else label = "Débil";

  const acceptable = longEnough && (label === "Seguro" || label === "Muy seguro");
  return { label, acceptable };
}
