/** โหลดสไตล์ DevExtreme/Document Viewer เฉพาะหน้าที่ใช้ (ไม่ให้บวม bundle หลัก) — ไฟล์สร้างจาก angular.json bundleName "dx-viewer" */
export function ensureDxStyles() {
  if (document.getElementById('dx-viewer-css')) return;
  const l = document.createElement('link');
  l.id = 'dx-viewer-css'; l.rel = 'stylesheet'; l.href = '/dx-viewer.css';
  document.head.appendChild(l);
}
