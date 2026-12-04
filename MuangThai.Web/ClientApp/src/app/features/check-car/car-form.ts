import { Injectable, inject, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';
import { DialogService } from '../../core/dialog.service';

export interface CheckItem { ItemID: string; ItemName: string; ItemAlias: string | null; ItemChecked: boolean; ItemStatus: boolean; }
export interface CarBrand { CarBrandID: string; CarBrandName: string; }
export interface CarModel { CarModelID: string; CarModelName: string; }
export interface Province { PrvId: number; PrvShort: string; PrvName: string; }
export interface FuelType { FuelType: string; CarType: string; }
export interface CarBodyOption { code: string; name: string; }

/** ข้อมูลฟอร์มเช็คเบี้ย (ตรงกับ CheckPremModel ฝั่งเซิร์ฟเวอร์ / Data/GetCheckPremData) */
export interface CheckPremForm {
  JobType: string; CarBody: string; CarUse: string; CarBrand: string; CarBrandName: string; CarModel: string; CarModelName: string;
  CarYear: string; CarProv: string; EngineSize: string; DoorSize: string; Transmission: string; FuelType: string; SumInsure: string;
  SaleType: string; SaleGroupCode: string; PolTypeList: CheckItem[]; RenovTypeList: CheckItem[];
  [k: string]: unknown;
}

export const BRAND_SHORTCUTS: Record<string, string> = {
  toyota: 'TOYO', honda: 'HOND', nissan: 'NISS', mitsubishi: 'MITS', mazda: 'MAZD', ford: 'FORD', isuzu: 'ISUZ',
};

const BODY_BY_THAI: Record<string, CarBodyOption> = {
  'เก๋ง': { code: 'sedan', name: 'รถเก๋ง, กระบะ 4 ประตู' },
  'กระบะ': { code: 'pickup', name: 'กระบะ 2 ประตู' },
  'ตู้': { code: 'van', name: 'รถตู้' },
};

/** แพ็กพารามิเตอร์ค้นหาเป็นสตริง "jt=..|cb=..|..." แบบเดียวกับ URL ของแอปเดิม */
export function buildSearchParam(f: CheckPremForm): string {
  const list = (items: CheckItem[], key: string) => {
    const ids = items.filter(i => i.ItemChecked).map(i => i.ItemID);
    return ids.length ? `|${key}=` + ids.join(',') + ',' : '';
  };
  return `jt=${f.JobType}|cb=${f.CarBrand}|cbn=${f.CarBrandName}|cm=${f.CarModel}|cmn=${f.CarModelName}|cbd=${f.CarBody}|cus=${f.CarUse}` +
    `|cpv=${f.CarProv}|cy=${f.CarYear}|es=${f.EngineSize}|ds=${f.DoorSize}|ts=${f.Transmission}|ft=${f.FuelType}|si=${f.SumInsure}` +
    list(f.PolTypeList, 'cp') + list(f.RenovTypeList, 'rt') + (f.SaleType ? '|st=' + f.SaleType : '');
}

export function applySearchParam(key: string, f: CheckPremForm): void {
  const map: Record<string, keyof CheckPremForm> = {
    jt: 'JobType', cbd: 'CarBody', cus: 'CarUse', cb: 'CarBrand', cbn: 'CarBrandName', cm: 'CarModel', cmn: 'CarModelName',
    cpv: 'CarProv', cy: 'CarYear', es: 'EngineSize', ds: 'DoorSize', ts: 'Transmission', ft: 'FuelType', si: 'SumInsure', st: 'SaleType',
  };
  for (const part of key.split('|')) {
    const i = part.indexOf('=');
    if (i < 0) continue;
    const k = part.slice(0, i), v = part.slice(i + 1);
    if (map[k]) (f[map[k]] as string) = v;
    else if (k === 'cp' || k === 'rt') {
      const ids = v.split(',').filter(Boolean);
      for (const it of k === 'cp' ? f.PolTypeList : f.RenovTypeList) if (ids.includes(String(it.ItemID))) it.ItemChecked = true;
    }
  }
}

/**
 * ตรรกะ dropdown ต่อเนื่อง (ยี่ห้อ → รุ่น → ปี → เครื่อง → ประตู → เกียร์ → เชื้อเพลิง → ทุนประกัน)
 * ที่ AngularJS เดิมเขียนซ้ำใน CheckPrem และ CheckCarSearch รวมไว้ที่เดียว
 */
@Injectable()
export class CarFormService {
  private readonly api = inject(ApiService);
  private readonly dialog = inject(DialogService);

  readonly form = signal<CheckPremForm | null>(null);
  readonly brands = signal<CarBrand[]>([]);
  readonly provinces = signal<Province[]>([]);
  readonly models = signal<CarModel[]>([]);
  readonly years = signal<number[]>([]);
  readonly engines = signal<string[]>([]);
  readonly doors = signal<string[]>([]);
  readonly transmissions = signal<string[]>([]);
  readonly fuels = signal<FuelType[]>([]);
  readonly bodies = signal<CarBodyOption[]>([]);
  readonly sumInsures = signal<{ SumInsure: number }[]>([]);
  readonly sumInsureLoading = signal(false);

  private sumTimer: ReturnType<typeof setTimeout> | undefined;
  private sumReq = 0;

  async init(paramKey?: string): Promise<CheckPremForm> {
    const [form, brands, provs] = await Promise.all([
      this.api.get<CheckPremForm>('/Data/GetCheckPremData'),
      this.api.get<CarBrand[]>('/Data/GetCarBrand'),
      this.api.get<Province[]>('/Data/GetCarProvince'),
    ]);
    if (paramKey) applySearchParam(paramKey, form);
    this.brands.set(brands);
    this.provinces.set([...provs].sort((a, b) => a.PrvName.localeCompare(b.PrvName, 'th')));
    this.form.set(form);
    if (paramKey) {
      // โหลดรายการที่ขึ้นกับค่าที่เลือกไว้แล้ว (เปิดหน้าด้วยพารามิเตอร์)
      await this.loadModels(); await this.loadYears(); await this.loadEngines(); await this.loadDoors(); await this.loadTransmissions();
      await this.loadFuels(false); this.refreshBodies(); this.scheduleSumInsure();
    }
    return form;
  }

  private get f(): CheckPremForm { return this.form()!; }

  private resetFrom(level: 'brand' | 'model' | 'year' | 'engine' | 'door' | 'trans' | 'fuel') {
    const f = this.f;
    const order = ['brand', 'model', 'year', 'engine', 'door', 'trans', 'fuel'];
    const i = order.indexOf(level);
    if (i <= 0) { f.CarModel = ''; f.CarModelName = ''; this.models.set([]); }
    if (i <= 1) { f.CarYear = ''; this.years.set([]); }
    if (i <= 2) { f.EngineSize = ''; this.engines.set([]); }
    if (i <= 3) { f.DoorSize = ''; this.doors.set([]); }
    if (i <= 4) { f.Transmission = ''; this.transmissions.set([]); }
    if (i <= 5) { f.FuelType = ''; this.fuels.set([]); f.CarBody = ''; this.bodies.set([]); }
    if (i <= 6) { f.CarBody = ''; this.bodies.set([]); }
    f.SumInsure = ''; this.sumInsures.set([]);
  }

  pickBrandShortcut(name: string) { this.f.CarBrand = BRAND_SHORTCUTS[name] ?? ''; return this.brandChanged(); }

  async brandChanged() {
    const f = this.f;
    // เหมือน carBrandChange() เดิม: ต้องเลือกประเภทประกันภัยรถยนต์ก่อน ไม่งั้นแจ้งเตือนและล้างยี่ห้อ
    if (!f.JobType) {
      void this.dialog.warning('คุณยังไม่ได้เลือกประเภทประกันภัยรถยนต์');
      f.CarBrand = '';
      return;
    }
    f.CarBrandName = this.brands().find(b => b.CarBrandID === f.CarBrand)?.CarBrandName ?? '';
    this.resetFrom('brand');
    await this.loadModels();
    this.scheduleSumInsure();
  }

  async modelChanged() {
    const f = this.f;
    f.CarModelName = this.models().find(m => m.CarModelID === f.CarModel)?.CarModelName ?? '';
    this.resetFrom('model');
    await this.loadYears();
    this.scheduleSumInsure();
  }
  async yearChanged() { this.resetFrom('year'); await this.loadEngines(); this.scheduleSumInsure(); }
  async engineChanged() { this.resetFrom('engine'); await this.loadDoors(); this.scheduleSumInsure(); }
  async doorChanged() { this.resetFrom('door'); await this.loadTransmissions(); this.scheduleSumInsure(); }
  async transmissionChanged() { this.resetFrom('trans'); await this.loadFuels(true); }
  fuelChanged() { this.f.CarBody = ''; this.refreshBodies(); this.f.SumInsure = ''; this.sumInsures.set([]); this.scheduleSumInsure(); }

  private async loadModels() {
    const f = this.f;
    const data = await this.api.get<CarModel[]>('/Data/GetCarModel', { carBody: f.CarBody, carUse: f.CarUse, carBrand: f.CarBrand });
    this.models.set(data);
    if (data.length === 1 && !f.CarModel) { f.CarModel = data[0].CarModelID; await this.modelChanged(); }
  }
  private async loadYears() {
    const f = this.f;
    const data = await this.api.get<number[]>('/Data/GetCarYear', { carBrand: f.CarBrand, carModel: f.CarModel });
    this.years.set(data);
    if (data.length === 1 && !f.CarYear) { f.CarYear = String(data[0]); await this.yearChanged(); }
  }
  private async loadEngines() {
    const f = this.f;
    const data = await this.api.get<string[]>('/Data/GetEngineSize', { carBrand: f.CarBrand, carModel: f.CarModel, carYear: f.CarYear });
    this.engines.set(data);
    if (data.length === 1 && !f.EngineSize) { f.EngineSize = String(data[0]); await this.engineChanged(); }
  }
  private async loadDoors() {
    const f = this.f;
    const data = await this.api.get<string[]>('/Data/GetDoorSize', { carBrand: f.CarBrand, carModel: f.CarModel, carYear: f.CarYear, engineSize: f.EngineSize });
    this.doors.set(data);
    if (data.length === 1 && !f.DoorSize) { f.DoorSize = String(data[0]); await this.doorChanged(); }
  }
  private async loadTransmissions() {
    const f = this.f;
    const data = await this.api.get<string[]>('/Data/GetTransmission',
      { carBrand: f.CarBrand, carModel: f.CarModel, carYear: f.CarYear, engineSize: f.EngineSize, doorSize: f.DoorSize });
    this.transmissions.set(data);
    if (data.length === 1 && !f.Transmission) { f.Transmission = data[0]; await this.transmissionChanged(); }
  }
  private async loadFuels(autoPick: boolean) {
    const f = this.f;
    const data = await this.api.post<FuelType[]>('/Data/GetFuelType', {
      carBrand: f.CarBrand, carModel: f.CarModel, carYear: f.CarYear, engineSize: f.EngineSize, doorSize: f.DoorSize, transmission: f.Transmission,
    });
    this.fuels.set(data);
    if (autoPick && data.length === 1) { f.FuelType = data[0].FuelType; this.fuelChanged(); } else this.scheduleSumInsure();
  }

  refreshBodies() {
    const f = this.f;
    const fuel = this.fuels().find(x => x.FuelType === f.FuelType);
    const list = (fuel?.CarType ?? '').split(',').map(t => BODY_BY_THAI[t]).filter((x): x is CarBodyOption => !!x);
    this.bodies.set(list);
    if (list.length === 1) f.CarBody = list[0].code;
  }

  jobTypeChanged(id: string) {
    this.f.JobType = id;
    for (const p of this.f.PolTypeList) p.ItemChecked = false;
    this.f.SumInsure = ''; this.sumInsures.set([]);
    this.scheduleSumInsure();
  }

  /** ค้นหาทุนประกัน (หน่วงเวลาเหมือน debounce 400ms ของเดิม และทิ้งผลของคำขอเก่า) */
  scheduleSumInsure() {
    clearTimeout(this.sumTimer);
    this.sumTimer = setTimeout(() => void this.loadSumInsure(), 400);
  }
  isReadyForSearch(): boolean {
    const f = this.f;
    return !!(f.JobType && f.CarBody && f.CarUse && f.CarBrand && f.CarModel && f.CarYear && f.EngineSize && f.DoorSize &&
      f.Transmission && f.FuelType && f.CarProv && f.PolTypeList.some(p => p.ItemChecked));
  }
  private async loadSumInsure() {
    if (!this.form() || !this.isReadyForSearch()) return;
    const id = ++this.sumReq;
    this.sumInsureLoading.set(true);
    try {
      const data = await this.api.post<{ SumInsure: number }[]>('/Data/GetSumInsuredOfCoverage', { model: this.f });
      if (id === this.sumReq) {
        const seen = new Set<number>();
        this.sumInsures.set(data.filter(x => !seen.has(x.SumInsure) && !!seen.add(x.SumInsure)));
      }
    } finally { if (id === this.sumReq) this.sumInsureLoading.set(false); }
  }
}
