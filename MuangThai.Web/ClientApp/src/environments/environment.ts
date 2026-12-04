/** ค่าตั้งต้นฝั่ง client — ใช้ same origin เสมอ (ไม่มี CORS) dev ใช้ proxy.conf.json ส่ง /api ไป ASP.NET Core */
export const environment = {
  production: false,
  apiBase: '/api',
};
