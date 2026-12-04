import { bootstrapApplication } from '@angular/platform-browser';
import config from 'devextreme/core/config';
import { licenseKey } from './.devextreme/license-key';
import { appConfig } from './app/app.config';
import { App } from './app/app';

// License ของ DevExtreme (สร้างตอน build จากตัวแปร DevExpress_License — ไฟล์นี้ไม่เข้า git)
config({ licenseKey });

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
