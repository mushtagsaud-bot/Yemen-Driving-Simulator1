import { useCallback, useMemo, useState } from "react";
import Board3D from "./Board3D";

type Part = {
  id: string;
  name: string;
  family: string;
  description: string;
  role: string;
};

const parts: Part[] = [
  { id: "board", name: "لوحة الدائرة المطبوعة PCB", family: "اللوحة", description: "اللوحة الخضراء التي تربط العناصر كهربائياً وميكانيكياً. يظهر النموذج ثقوب التثبيت والمسارات النحاسية بصورة توضيحية.", role: "قاعدة التجميع والربط بين المكونات." },
  { id: "module", name: "وحدة ESP32-WROOM", family: "المعالج والاتصال", description: "وحدة تحتوي على متحكم ESP32 وذاكرة وهوائي لاسلكي. أبعادها وتفاصيل الهوائي في هذا النموذج تقريبية بصرياً.", role: "تنفيذ البرنامج والاتصال عبر Wi‑Fi وBluetooth." },
  { id: "usb", name: "موصل Micro‑USB", family: "التغذية والبرمجة", description: "منفذ توصيل USB بالطاقة والحاسوب. الشكل الداخلي للموصل مبسط لأغراض التعلم.", role: "توفير الطاقة والاتصال بجسر USB إلى UART." },
  { id: "bridge", name: "جسر USB إلى UART", family: "البرمجة", description: "دائرة وسيطة تنقل البيانات التسلسلية بين منفذ USB والمتحكم. نوع الشريحة وتفاصيلها تحتاج مطابقة نسخة اللوحة الفعلية.", role: "رفع البرنامج وإتاحة الاتصال التسلسلي." },
  { id: "regulator", name: "منظم الجهد", family: "التغذية", description: "دائرة تخفض جهد التغذية إلى مستوى مناسب للوحة. شكل الحزمة الإلكترونية هنا تمثيل هندسي مبسط.", role: "تنظيم جهد التغذية للدوائر." },
  { id: "boot", name: "زر BOOT", family: "التحكم", description: "زر يستخدم أثناء الدخول إلى وضع تحميل البرنامج، وفق تسلسل التشغيل المناسب.", role: "اختيار وضع الإقلاع/تحميل البرنامج." },
  { id: "enable", name: "زر EN / RESET", family: "التحكم", description: "زر إعادة تشغيل المتحكم عبر خط التمكين EN.", role: "إعادة تشغيل المتحكم." },
  { id: "led", name: "مؤشر الطاقة", family: "المؤشرات", description: "مؤشر ضوئي يوضح وجود تغذية على اللوحة في النسخ التي تتضمنه.", role: "إظهار حالة التغذية بصرياً." },
  { id: "capacitors", name: "مكثفات SMD", family: "المكونات السطحية", description: "عناصر صغيرة لتنعيم واستقرار الجهد وتقليل الضوضاء الكهربائية.", role: "ترشيح وتثبيت التغذية." },
  { id: "resistors", name: "مقاومات SMD", family: "المكونات السطحية", description: "عناصر تحدد التيار أو مستويات الإشارة بحسب موضعها في الدائرة.", role: "ضبط التيار والإشارات." },
  { id: "power-circuit", name: "عناصر دائرة التغذية", family: "المكونات السطحية", description: "مجموعة تمثيلية لعناصر صغيرة مرتبطة بدائرة التغذية.", role: "المساهمة في تهيئة الطاقة والإشارات." },
  { id: "header-left", name: "صف الأرجل J2", family: "التوصيلات", description: "صف من 19 طرفاً للتوصيل مع Breadboard والأسلاك. ترتيب أسماء الإشارات سيُطابق لاحقاً مع مخطط النسخة المحددة.", role: "إتاحة الوصول إلى أطراف الإدخال والإخراج." },
  { id: "header-right", name: "صف الأرجل J3", family: "التوصيلات", description: "الصف المقابل ويضم 19 طرفاً. يمكن اختيار الصف وفحصه بصورة مستقلة.", role: "إتاحة أطراف التغذية والإشارات." }
];

function Icon({ name }: { name: string }) {
  const paths: Record<string, string> = {
    chip: "M8 3v3m8-3v3M8 18v3m8-3v3M3 8h3m-3 8h3m12-8h3m-3 8h3M7 7h10v10H7z",
    cube: "m12 3 9 5-9 5-9-5 9-5Zm-9 5v9l9 5 9-5V8m-9 5v9",
    power: "M12 2v10m6.4-6.4a8 8 0 1 1-12.8 0",
    layers: "m12 3 9 5-9 5-9-5 9-5Zm-9 9 9 5 9-5M3 16l9 5 9-5",
    rotate: "M20 7v5h-5M4 17v-5h5m-4-3a8 8 0 0 1 13-3l2 1m-16 8-2 1a8 8 0 0 0 13 3",
    info: "M12 16v-4m0-4h.01M22 12a10 10 0 1 1-20 0 10 10 0 0 1 20 0Z",
    check: "m5 12 4 4L19 6"
  };
  return <svg viewBox="0 0 24 24" aria-hidden="true"><path d={paths[name] || paths.info} /></svg>;
}

export default function App() {
  const [selectedId, setSelectedId] = useState("module");
  const [exploded, setExploded] = useState(false);
  const [powered, setPowered] = useState(false);
  const [resetKey, setResetKey] = useState(0);
  const [tab, setTab] = useState<"details" | "pins">("details");
  const [filter, setFilter] = useState("الكل");

  const selected = useMemo(() => parts.find((part) => part.id === selectedId) || parts[0], [selectedId]);
  const categories = ["الكل", ...Array.from(new Set(parts.map((part) => part.family)))];
  const filteredParts = filter === "الكل" ? parts : parts.filter((part) => part.family === filter);

  const selectPart = useCallback((id: string) => {
    if (id === "board") {
      setSelectedId("board");
      return;
    }
    setSelectedId(id);
    setTab("details");
  }, []);

  return (
    <main className="app-shell">
      <header className="topbar">
        <div className="brand-lockup">
          <div className="brand-mark"><Icon name="chip" /></div>
          <div>
            <div className="brand-title">مختبر إنترنت الأشياء</div>
            <div className="brand-subtitle">SMART HOME · 3D LAB</div>
          </div>
        </div>
        <div className="topbar-meta">
          <span className="live-dot" />
          <span>بيئة تعليمية تفاعلية</span>
          <span className="version-pill">الإصدار الأولي 0.1</span>
        </div>
      </header>

      <section className="intro-row">
        <div>
          <div className="eyebrow">المختبر المنزلي · المكوّن الأول</div>
          <h1>لوحة ESP32 DevKitC</h1>
          <p>استكشف اللوحة من جميع الجهات، حدّد القطع، وتعلّم كيف تتصل مكونات نظام المنزل الذكي.</p>
        </div>
        <div className="board-state">
          <span className={powered ? "state-indicator on" : "state-indicator"} />
          <div><strong>{powered ? "حالة التغذية: مفعّلة افتراضياً" : "حالة التغذية: غير مفعّلة"}</strong><small>تحكم تعليمي بالواجهة فقط</small></div>
        </div>
      </section>

      <section className="workspace">
        <div className="viewer-column">
          <div className="viewer-toolbar">
            <div className="viewer-label"><span className="viewer-dot" /> عارض المجسم ثلاثي الأبعاد</div>
            <div className="viewer-actions">
              <button className={exploded ? "tool-button active" : "tool-button"} onClick={() => setExploded((value) => !value)}><Icon name="layers" />{exploded ? "إعادة التجميع" : "تفكيك توضيحي"}</button>
              <button className="tool-button icon-only" aria-label="إعادة زاوية العرض" onClick={() => setResetKey((value) => value + 1)}><Icon name="rotate" /></button>
            </div>
          </div>
          <Board3D exploded={exploded} resetKey={resetKey} onSelect={selectPart} />
          <div className="viewer-footer">
            <span><i className="key-orbit" /> تدوير</span>
            <span><i className="key-zoom" /> تكبير وتصغير</span>
            <span><i className="key-select" /> اختيار القطعة</span>
            <span className="model-note">النموذج بصري تعليمي، وليس ملف CAD تصنيعياً.</span>
          </div>
        </div>

        <aside className="inspector">
          <div className="inspector-heading">
            <div><div className="eyebrow">INSPECTOR</div><h2>فحص المكونات</h2></div>
            <span className="count-chip">{parts.length} مكوّناً</span>
          </div>
          <div className="tabs">
            <button className={tab === "details" ? "tab active" : "tab"} onClick={() => setTab("details")}><Icon name="info" /> تفاصيل القطعة</button>
            <button className={tab === "pins" ? "tab active" : "tab"} onClick={() => setTab("pins")}>الأرجل والتوصيل</button>
          </div>

          {tab === "details" ? (
            <div className="detail-panel">
              <div className="part-kicker">{selected.family}</div>
              <h3>{selected.name}</h3>
              <p className="part-description">{selected.description}</p>
              <div className="role-card"><span>وظيفة المكوّن</span><p>{selected.role}</p></div>
              <div className="selection-tip"><Icon name="check" /> اضغط على أي قطعة في المجسم لتحديدها وفحصها.</div>
            </div>
          ) : (
            <div className="pins-panel">
              <div className="pin-summary"><strong>38</strong><span>طرف توصيل إجمالي</span></div>
              <div className="pin-row"><b>J2</b><span>19 طرفاً في الصف الأيسر</span><button onClick={() => selectPart("header-left")}>تحديد</button></div>
              <div className="pin-row"><b>J3</b><span>19 طرفاً في الصف الأيمن</span><button onClick={() => selectPart("header-right")}>تحديد</button></div>
              <p className="fine-print">هذه مرحلة عرض مجموعات الأرجل فقط. سنضيف أسماء GPIO ووظائف كل طرف بعد مطابقتها مع مخطط ESP32-DevKitC V4 الرسمي، لتجنب عرض تعيينات غير دقيقة.</p>
            </div>
          )}

          <div className="inspector-divider" />
          <div className="component-list-heading"><h3>مكوّنات اللوحة</h3><span>اختر للفحص</span></div>
          <div className="filter-strip">
            {categories.map((category) => <button key={category} className={filter === category ? "filter-chip active" : "filter-chip"} onClick={() => setFilter(category)}>{category}</button>)}
          </div>
          <div className="component-list">
            {filteredParts.map((part) => (
              <button key={part.id} className={selectedId === part.id ? "component-item selected" : "component-item"} onClick={() => selectPart(part.id)}>
                <span className="component-bullet" />
                <span className="component-copy"><strong>{part.name}</strong><small>{part.family}</small></span>
                <span className="chevron">‹</span>
              </button>
            ))}
          </div>
        </aside>
      </section>

      <section className="learning-strip">
        <div className="learning-icon"><Icon name="cube" /></div>
        <div className="learning-copy"><strong>خطوة المختبر الحالية</strong><p>التعرّف على بنية لوحة ESP32 قبل توصيلها بالحساسات وباقي أجهزة المنزل الذكي.</p></div>
        <div className="learning-actions">
          <button className={powered ? "power-button is-on" : "power-button"} onClick={() => setPowered((value) => !value)}><Icon name="power" />{powered ? "إيقاف الحالة الافتراضية" : "تفعيل الحالة الافتراضية"}</button>
          <span className="not-simulation">لا يحاكي هذا الزر الدائرة الكهربائية فعلياً.</span>
        </div>
      </section>

      <footer className="footer">
        <span>SMART HOME IoT 3D LABORATORY</span>
        <span>واجهة أولية · ستُضاف المحاكاة الكهربائية والتوصيلات في مراحل لاحقة</span>
      </footer>
    </main>
  );
}