/** โหลด jQuery + Bootstrap (modal) + Slim image cropper ที่หน้าผู้ดูแลเดิมใช้ (ไฟล์ชุดเดียวกับเว็บเดิม) */
let loading: Promise<void> | null = null;
const BASE = '/assets/mti/';

function script(src: string) {
  return new Promise<void>((res, rej) => { const s = document.createElement('script'); s.src = src; s.onload = () => res(); s.onerror = () => rej(new Error(src)); document.head.appendChild(s); });
}
export function ensureAdminLibs() {
  if (!loading) {
    const css = document.createElement('link'); css.rel = 'stylesheet'; css.href = BASE + 'slim/slim.min.css'; document.head.appendChild(css);
    loading = (async () => {
      if (!(window as any).jQuery) await script(BASE + 'jqueryui/jquery-2.1.4.js');
      if (!(window as any).jQuery.fn.modal) await script(BASE + 'jqueryui/bootstrap.min.js');
      await script(BASE + 'slim/slim.jquery.min.js');
    })();
  }
  return loading;
}
