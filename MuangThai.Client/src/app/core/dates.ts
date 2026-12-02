/** วันที่แบบแอปเดิม dd/MM/yyyy (รับปี พ.ศ. ได้) */
export function parseAppDate(s: string | null | undefined): Date | null {
  if (!s) return null;
  const p = String(s).split('/');
  if (p.length !== 3) return null;
  const d = parseInt(p[0], 10), m = parseInt(p[1], 10) - 1;
  let y = parseInt(p[2], 10);
  if ([d, m, y].some(isNaN)) return null;
  if (y > 2400) y -= 543;
  const dt = new Date(y, m, d);
  return dt.getFullYear() === y && dt.getMonth() === m && dt.getDate() === d ? dt : null;
}

export function formatAppDate(dt: Date | null | undefined): string {
  if (!dt || isNaN(dt.getTime())) return '';
  return `${String(dt.getDate()).padStart(2, '0')}/${String(dt.getMonth() + 1).padStart(2, '0')}/${dt.getFullYear()}`;
}

export function coverageDays(start: string, end: string): number {
  const a = parseAppDate(start), b = parseAppDate(end);
  return a && b && b >= a ? Math.round((b.getTime() - a.getTime()) / 86400000) : 0;
}

export const isPhoneNumber = (v: string | null | undefined, length: number, required: boolean): boolean =>
  !v ? !required : new RegExp(`^[0-9]{${length}}$`).test(v);
