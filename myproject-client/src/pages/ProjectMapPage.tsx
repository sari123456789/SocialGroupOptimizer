import type { ReactNode } from 'react'
import { AppShell } from '../components/layout/AppShell'

const clientRoutes = [
  {
    path: '/login',
    access: 'פתוח ללא התחברות',
    page: 'LoginPage',
    file: 'src/pages/LoginPage.tsx',
    purpose: 'כניסה או רישום מנהל חדש למערכת.',
    mainFunctions: 'handleSubmit, switchMode',
    api: 'POST /api/auth/login, POST /api/auth/register',
  },
  {
    path: '/',
    access: 'מוגן על ידי ProtectedRoute',
    page: 'DashboardPage',
    file: 'src/pages/DashboardPage.tsx',
    purpose: 'מסך הבית אחרי התחברות. מציג את כל החלוקות של המנהל.',
    mainFunctions: 'loadAssignments',
    api: 'GET /api/assignments',
  },
  {
    path: '/participants',
    access: 'מוגן על ידי ProtectedRoute',
    page: 'ParticipantsPage',
    file: 'src/pages/ParticipantsPage.tsx',
    purpose: 'צפייה במשתתפים לפי חלוקה, חיפוש וסינון לפי סיווג.',
    mainFunctions: 'loadAssignments, loadParticipants, filteredParticipants',
    api: 'GET /api/assignments, GET /api/assignments/{id}/participants',
  },
  {
    path: '/assignments/new',
    access: 'מוגן על ידי ProtectedRoute',
    page: 'CreateAssignmentPage',
    file: 'src/pages/CreateAssignmentPage.tsx',
    purpose: 'יצירת חלוקה חדשה מקובץ Excel, מהזנה ידנית או ממשתתפים קיימים.',
    mainFunctions:
      'handleDownloadTemplate, validateSettings, handleImport, submitParticipants, finishAssignmentCreation',
    api:
      'GET /api/assignments/template, POST /api/assignments/import, POST /api/assignments/create-from-participants, POST /api/assignments/{id}/validate',
  },
  {
    path: '/assignments/:assignmentId',
    access: 'מוגן על ידי ProtectedRoute',
    page: 'AssignmentDetailPage',
    file: 'src/pages/AssignmentDetailPage.tsx',
    purpose: 'פרטי חלוקה, אימות, תוצאות שיבוץ, משתתפים, אילוצים ושינויים ידניים.',
    mainFunctions:
      'loadDetail, resetSettingsForm, applyEditResult, handleSaveSettings, handleValidate, withSaving',
    api:
      'GET/PUT /api/assignments/{id}, POST /validate, CRUD participants, CRUD constraints, manual move, explanation',
  },
  {
    path: '/project-map',
    access: 'פתוח ללא התחברות',
    page: 'ProjectMapPage',
    file: 'src/pages/ProjectMapPage.tsx',
    purpose: 'דף הסבר להגשה: מפת מסכים, ניתוב, פונקציות, API ושכבות הפרויקט.',
    mainFunctions: 'ProjectMapPage, Section, DataTable, BulletList',
    api: 'אין קריאת שרת. הדף סטטי ותיעודי.',
  },
  {
    path: '*',
    access: 'כל משתמש',
    page: 'Navigate',
    file: 'src/App.tsx',
    purpose: 'כל כתובת לא מוכרת מוחזרת לדשבורד.',
    mainFunctions: 'App',
    api: 'אין',
  },
]

const frontEndFiles = [
  {
    topic: 'שורש האפליקציה וניתוב',
    items: [
      ['src/App.tsx', 'App', 'עוטף את האפליקציה ב-AuthProvider וב-BrowserRouter ומגדיר את כל ה-Routes.'],
      [
        'src/components/layout/ProtectedRoute.tsx',
        'ProtectedRoute',
        'בודק אם יש התחברות. אם אין, מפנה ל-/login; אם יש, מציג את הדף המבוקש.',
      ],
      ['src/components/layout/AppShell.tsx', 'AppShell', 'מסגרת אחידה למסכים הפנימיים: TopBar, רוחב עמוד ותוכן.'],
      ['src/components/layout/TopBar.tsx', 'TopBar', 'תפריט עליון עם קישורים לדשבורד, משתתפים, מפת פרויקט והתנתקות.'],
    ],
  },
  {
    topic: 'ניהול התחברות בצד לקוח',
    items: [
      ['src/context/AuthContext.tsx', 'AuthProvider', 'שומר session, מספק התחברות/רישום/התנתקות לכל האפליקציה.'],
      ['src/context/AuthContext.tsx', 'handleLogin', 'קורא ל-login service ושומר session שהתקבל מהשרת.'],
      ['src/context/AuthContext.tsx', 'handleRegister', 'קורא ל-register service ושומר session אחרי רישום מוצלח.'],
      ['src/context/AuthContext.tsx', 'logout', 'מוחק session ומחזיר את המשתמש למצב לא מחובר.'],
      ['src/context/AuthContext.tsx', 'useAuth', 'Hook מרכזי לקבלת session, isAuthenticated ופעולות Auth.'],
      ['src/services/apiClient.ts', 'loadAuthSession', 'טוען session מ-sessionStorage.'],
      ['src/services/apiClient.ts', 'saveAuthSession', 'שומר session ב-sessionStorage.'],
      ['src/services/apiClient.ts', 'clearAuthSession', 'מוחק session שמור.'],
      ['src/services/apiClient.ts', 'getAuthToken', 'מחזיר את ה-JWT הנוכחי אם קיים.'],
      ['src/services/apiClient.ts', 'notifySessionExpired', 'מנקה session ומשדר אירוע תפוגת התחברות.'],
      ['src/services/apiClient.ts', 'resolveRequestUrl', 'מחבר כתובת API לבסיס מתוך VITE_API_BASE_URL אם הוגדר.'],
      ['src/services/apiClient.ts', 'authFetch', 'עטיפה ל-fetch שמוסיפה Authorization ומטפלת ב-401 ובשגיאות רשת.'],
      ['src/services/authService.ts', 'login', 'שולח פרטי התחברות לשרת ושומר session.'],
      ['src/services/authService.ts', 'register', 'שולח רישום מנהל חדש ושומר session.'],
      ['src/services/authService.ts', 'verifySession', 'בודק שה-token עדיין תקף על ידי קריאה ל-/api/assignments.'],
    ],
  },
  {
    topic: 'דפים ראשיים',
    items: [
      ['src/pages/LoginPage.tsx', 'LoginPage', 'מסך כניסה ורישום. מנהל mode, שדות, שגיאות וטעינה.'],
      ['src/pages/LoginPage.tsx', 'handleSubmit', 'מונע submit רגיל, מאמת סיסמאות ברישום וקורא login/register.'],
      ['src/pages/LoginPage.tsx', 'switchMode', 'מעביר בין כניסה לרישום ומאפס שגיאות וסיסמאות.'],
      ['src/pages/DashboardPage.tsx', 'DashboardPage', 'מציג רשימת חלוקות, מצב טעינה, מצב ריק ושגיאות.'],
      ['src/pages/DashboardPage.tsx', 'loadAssignments', 'טוען חלוקות של המנהל ומטפל בפג תוקף session או שגיאת חיבור.'],
      ['src/pages/ParticipantsPage.tsx', 'ParticipantsPage', 'מסך צפייה במשתתפים לפי חלוקה וסיווג.'],
      ['src/pages/ParticipantsPage.tsx', 'loadAssignments', 'טוען חלוקות ובוחר ברירת מחדל לחלוקה הראשונה.'],
      ['src/pages/ParticipantsPage.tsx', 'loadParticipants', 'טוען משתתפים לחלוקה שנבחרה ומאפס חיפוש/סיווג.'],
      ['src/pages/ParticipantsPage.tsx', 'filteredParticipants', 'מסנן משתתפים לפי סיווג נבחר וטקסט חיפוש.'],
    ],
  },
  {
    topic: 'יצירת חלוקה',
    items: [
      ['src/pages/CreateAssignmentPage.tsx', 'CreateAssignmentPage', 'מסך יצירה בשלושה מצבים: Excel, ידני, מחלוקה קיימת.'],
      ['src/pages/CreateAssignmentPage.tsx', 'handleDownloadTemplate', 'מוריד תבנית Excel מהשרת.'],
      ['src/pages/CreateAssignmentPage.tsx', 'validateSettings', 'בודק מספר קבוצות וגודל מינימום/מקסימום לפני שליחה.'],
      ['src/pages/CreateAssignmentPage.tsx', 'finishAssignmentCreation', 'מריץ אימות ראשוני אחרי יצירה ומנווט לדף החלוקה.'],
      ['src/pages/CreateAssignmentPage.tsx', 'handleImport', 'מעלה קובץ Excel עם הגדרות, מטפל בשגיאות ומסיים יצירה.'],
      ['src/pages/CreateAssignmentPage.tsx', 'submitParticipants', 'יוצר חלוקה מרשימת משתתפים ידנית או קיימת.'],
      ['src/pages/CreateAssignmentPage.tsx', 'handleCreateFromParticipants', 'אוסף משתתפים שנבחרו מחלוקות קיימות ושולח ל-submitParticipants.'],
      ['src/pages/CreateAssignmentPage.tsx', 'handleCreateFromManual', 'שולח את הרשימה הידנית ל-submitParticipants.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'normalizeIdentity', 'מנקה תעודת זהות, כולל הסרת סיומת אחרי נקודה מקובצי Excel.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'isValidIdentity', 'בודק שתעודת זהות היא 9 ספרות.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'toListItem', 'ממיר משתתף שנבחר למבנה ParticipantListItem לצורך שימוש בטופס.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'CreateAssignmentManualEntry', 'ניהול רשימת משתתפים ידנית לפני יצירת חלוקה.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'closeForm', 'סוגר את חלון הוספה/עריכה ידנית.'],
      ['src/components/create-assignment/CreateAssignmentManualEntry.tsx', 'upsertParticipant', 'מוסיף או מעדכן משתתף ידני, כולל בדיקת כפילויות והעדפות תקינות.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'mapPreferences', 'ממיר העדפות ממבנה מדורג לרשימת מזהים.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'buildClassificationSelectionKey', 'יוצר מפתח ייחודי לבחירת סיווג בתוך חלוקה.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'CreateAssignmentParticipantPicker', 'מאפשר בחירת משתתפים מחלוקות קיימות, לפי חלוקה שלמה, סיווג או יחידים.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'ensureParticipantsLoaded', 'טוען משתתפים לחלוקה ומחזיק cache.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'mergeParticipantsIntoSelection', 'מוסיף קבוצת משתתפים לבחירה.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'removeParticipantsFromSelection', 'מסיר קבוצת משתתפים מהבחירה.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'toggleParticipant', 'מסמן או מבטל משתתף בודד.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'toggleAssignmentSelection', 'מסמן או מבטל את כל משתתפי החלוקה.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'toggleClassificationSelection', 'מסמן או מבטל את כל המשתתפים בסיווג מסוים.'],
      ['src/components/create-assignment/CreateAssignmentParticipantPicker.tsx', 'toggleAllVisible', 'מסמן או מבטל את כל המשתתפים המוצגים אחרי סינון.'],
      ['src/components/create-assignment/SelectableParticipantRow.tsx', 'SelectableParticipantRow', 'שורת משתתף עם checkbox לבחירה במסך יצירת חלוקה.'],
    ],
  },
  {
    topic: 'פרטי חלוקה, טאבים ושינויים',
    items: [
      ['src/pages/AssignmentDetailPage.tsx', 'AssignmentDetailPage', 'מסך מרכזי לחלוקה אחת עם טאבים: פרטים ואימות, משתתפים, אילוצים.'],
      ['src/pages/AssignmentDetailPage.tsx', 'loadDetail', 'טוען פרטי חלוקה לפי assignmentId מה-URL.'],
      ['src/pages/AssignmentDetailPage.tsx', 'resetSettingsForm', 'מעתיק נתוני חלוקה לשדות העריכה.'],
      ['src/pages/AssignmentDetailPage.tsx', 'applyEditResult', 'מאחד טיפול בתוצאת עריכה: שגיאות או detail מעודכן.'],
      ['src/pages/AssignmentDetailPage.tsx', 'handleSaveSettings', 'שומר שם והגדרות חלוקה.'],
      ['src/pages/AssignmentDetailPage.tsx', 'handleValidate', 'מריץ אימות/שיבוץ מחדש.'],
      ['src/pages/AssignmentDetailPage.tsx', 'withSaving', 'עוטף פעולות עריכה במצב saving ושגיאות פעולה.'],
      ['src/components/assignment/AssignmentOverviewTab.tsx', 'AssignmentOverviewTab', 'מציג סטטוס, ציון, תוצאות קבוצות, שגיאות אימות ועריכת הגדרות.'],
      ['src/components/assignment/AssignmentOverviewTab.tsx', 'InfoCard', 'תצוגת נתון קטן בפרטי החלוקה.'],
      ['src/components/assignment/AssignmentOverviewTab.tsx', 'NumberField', 'שדה מספרי לעריכת הגדרות.'],
      ['src/components/assignment/AssignmentParticipantsTab.tsx', 'AssignmentParticipantsTab', 'הוספה, עריכה ומחיקה של משתתפים בתוך חלוקה קיימת.'],
      ['src/components/assignment/AssignmentParticipantsTab.tsx', 'closeModal', 'סוגר מודל הוספה/עריכה של משתתף.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'AssignmentConstraintsTab', 'ניהול זוגות חובה, זוגות איסור ואילוצי סיווג.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'handleAddPair', 'מוסיף זוג חובה או זוג איסור לפי מצב הטופס.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'handleAddClassification', 'מוסיף כלל סיווג לפי מימד וסוג כלל.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'ConstraintList', 'מסגרת לרשימת אילוצים.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'ConstraintRow', 'שורת אילוץ עם כפתור מחיקה.'],
      ['src/components/assignment/AssignmentConstraintsTab.tsx', 'EmptyHint', 'הודעה כאשר אין אילוצים ברשימה.'],
      ['src/components/placement/PlacementResult.tsx', 'PlacementResult', 'מציג קבוצות שיבוץ, משתתפים בכל קבוצה וכפתור הסבר שיבוץ.'],
    ],
  },
  {
    topic: 'משתתפים ותצוגה',
    items: [
      ['src/components/participants/ParticipantForm.tsx', 'ParticipantForm', 'טופס מלא להוספה/עריכת משתתף, סיווגים והעדפות חברתיות.'],
      ['src/components/participants/ParticipantForm.tsx', 'handleAddClassification', 'מוסיף סיווג חדש לטופס.'],
      ['src/components/participants/ParticipantForm.tsx', 'handleAddPreference', 'מוסיף העדפה חברתית לרשימה.'],
      ['src/components/participants/ParticipantForm.tsx', 'movePreference', 'מעלה או מוריד העפה בסדר הדירוג.'],
      ['src/components/participants/ParticipantRow.tsx', 'ParticipantRow', 'שורת תצוגה למשתתף עם שם, תעודה, סיווגים והעדפות.'],
      ['src/components/participants/ParticipantNameWithId.tsx', 'ParticipantNameWithId', 'מציג שם משתתף ואם יש שם, מציג גם תעודת זהות קטנה.'],
      ['src/components/participants/ParticipantsSidebar.tsx', 'buildClassificationKey', 'יוצר מפתח סינון מסיווג: dimension|level.'],
      ['src/components/participants/ParticipantsSidebar.tsx', 'ParticipantsSidebar', 'סרגל צד לבחירת חלוקה וסינון לפי סיווג.'],
      ['src/utils/participantDisplay.ts', 'getParticipantInitial', 'מחזיר אות ראשונה לאווטאר.'],
      ['src/utils/participantDisplay.ts', 'getAvatarColorClass', 'בוחר צבע קבוע למשתתף לפי hash של תעודת הזהות.'],
      ['src/utils/participantDisplay.ts', 'getDisplayLabel', 'מחזיר שם תצוגה או תעודת זהות אם אין שם.'],
      ['src/utils/participantDisplay.ts', 'getParticipantSelectLabel', 'מחזיר תווית לבחירה כולל קבוצה אם קיימת.'],
      ['src/utils/participantDisplay.ts', 'hasDisplayName', 'בודק אם יש שם תצוגה אמיתי.'],
    ],
  },
  {
    topic: 'הסברים ושינויים ידניים',
    items: [
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'ParticipantExplanationDialog', 'חלון הסבר מדוע משתתף שובץ לקבוצה מסוימת.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'participantLabel', 'מחבר שם ותעודת זהות לתצוגה ידידותית.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'ExplanationBody', 'תוכן ההסבר: סיבות, חלופות העברה, חלופות החלפה וביצוע שינוי.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'isSelectableTransfer', 'בודק אם חלופת העברה ניתנת לבחירה.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'isSelectableSwap', 'בודק אם חלופת החלפה ניתנת לבחירה.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'buildRequest', 'ממיר חלופה שנבחרה לבקשת ManualMoveRequest.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'selectAlternative', 'שומר חלופה נבחרת ומאפס אישור חריגה ושגיאות.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'handleApply', 'מפעיל שינוי ידני מתוך חלון ההסבר.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'AlternativeScoreDelta', 'מציג שינוי צפוי בציון משתתף ובציון חלוקה.'],
      ['src/components/assignment/ParticipantExplanationDialog.tsx', 'ApplyPanel', 'אישור ביצוע שינוי, כולל checkbox לחריגה מאילוצים.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'ManualMoveDialog', 'חלון עצמאי להעברה או החלפה ידנית של משתתפים.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'participantLabel', 'יוצר תווית משתתף לבחירה כולל קבוצה נוכחית.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'resetPreview', 'מנקה תצוגה מקדימה ושגיאות אחרי שינוי בחירה.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'buildRequest', 'בונה בקשת Transfer או Swap מהטופס.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'handlePreview', 'מבקש מהשרת תצוגה מקדימה בלי לשמור.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'handleApply', 'שומר שינוי ידני אחרי בדיקה ואישור.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'PreviewPanel', 'מציג אם השינוי חוקי, דורש חריגה או חסום.'],
      ['src/components/assignment/ManualMoveDialog.tsx', 'TypeButton', 'כפתור בחירת סוג שינוי: העברה או החלפה.'],
    ],
  },
  {
    topic: 'שירותי API בצד לקוח',
    items: [
      ['src/services/assignmentService.ts', 'fetchAssignments', 'GET /api/assignments - טוען חלוקות לדשבורד ולבחירה.'],
      ['src/services/assignmentService.ts', 'downloadImportTemplate', 'GET /api/assignments/template - מוריד תבנית Excel.'],
      ['src/services/assignmentService.ts', 'importAssignmentFromExcel', 'POST /api/assignments/import - מעלה Excel ויוצר חלוקה.'],
      ['src/services/assignmentService.ts', 'createAssignmentFromParticipants', 'POST /api/assignments/create-from-participants - יוצר חלוקה מרשימת משתתפים.'],
      ['src/services/assignmentDetailService.ts', 'parseEditResponse', 'מפענח תשובת עריכה ל-detail מעודכן או רשימת שגיאות.'],
      ['src/services/assignmentDetailService.ts', 'fetchAssignmentDetail', 'GET /api/assignments/{id} - טוען פרטי חלוקה.'],
      ['src/services/assignmentDetailService.ts', 'updateAssignment', 'PUT /api/assignments/{id} - מעדכן שם והגדרות.'],
      ['src/services/assignmentDetailService.ts', 'addParticipant', 'POST /participants - מוסיף משתתף.'],
      ['src/services/assignmentDetailService.ts', 'updateParticipant', 'PUT /participants/{identity} - מעדכן משתתף.'],
      ['src/services/assignmentDetailService.ts', 'deleteParticipant', 'DELETE /participants/{identity} - מוחק משתתף.'],
      ['src/services/assignmentDetailService.ts', 'addMandatoryPair', 'POST /constraints/mandatory-pairs - מוסיף זוג חובה.'],
      ['src/services/assignmentDetailService.ts', 'deleteMandatoryPair', 'DELETE /constraints/mandatory-pairs/{id} - מוחק זוג חובה.'],
      ['src/services/assignmentDetailService.ts', 'addForbiddenPair', 'POST /constraints/forbidden-pairs - מוסיף זוג איסור.'],
      ['src/services/assignmentDetailService.ts', 'deleteForbiddenPair', 'DELETE /constraints/forbidden-pairs/{id} - מוחק זוג איסור.'],
      ['src/services/assignmentDetailService.ts', 'addClassificationConstraint', 'POST /constraints/classification - מוסיף כלל סיווג.'],
      ['src/services/assignmentDetailService.ts', 'deleteClassificationConstraint', 'DELETE /constraints/classification/{dimension} - מוחק כלל סיווג.'],
      ['src/services/assignmentDetailService.ts', 'isEditError', 'Type guard לתוצאת עריכה שנכשלה.'],
      ['src/services/assignmentDetailService.ts', 'validateAssignment', 'POST /api/assignments/{id}/validate - מריץ אימות ושיבוץ.'],
      ['src/services/assignmentDetailService.ts', 'statusLabel', 'מתרגם סטטוס לתווית עברית.'],
      ['src/services/assignmentDetailService.ts', 'statusBadgeClass', 'מחזיר מחלקות צבע לתג סטטוס.'],
      ['src/services/assignmentDetailService.ts', 'ruleTypeLabel', 'מתרגם סוג כלל סיווג לתווית עברית.'],
      ['src/services/participantsService.ts', 'fetchAssignmentParticipants', 'GET /participants - טוען משתתפים לחלוקה.'],
      ['src/services/explanationService.ts', 'fetchParticipantExplanation', 'GET /participants/{id}/explanation - טוען הסבר שיבוץ.'],
      ['src/services/manualMoveService.ts', 'previewManualMove', 'POST /manual-move/preview - בדיקת שינוי בלי שמירה.'],
      ['src/services/manualMoveService.ts', 'applyManualMove', 'POST /manual-move/apply - ביצוע שינוי ידני.'],
    ],
  },
]

const apiRoutes = [
  ['POST', '/api/auth/login', 'AuthController.Login', 'AuthService.AuthenticateAsync, JwtTokenService.CreateToken', 'התחברות מנהל והחזרת JWT.'],
  ['POST', '/api/auth/register', 'AuthController.Register', 'AuthService.RegisterAsync, JwtTokenService.CreateToken', 'רישום מנהל חדש והחזרת JWT.'],
  ['GET', '/api/Health', 'HealthController.Get', 'אין שירות עסקי', 'בדיקת חיים פשוטה לשרת.'],
  ['GET', '/api/assignments', 'AssignmentsController.List', 'AssignmentPlacementLoader.ListAssignmentsAsync', 'רשימת חלוקות של המנהל המחובר.'],
  ['GET', '/api/assignments/{assignmentId}', 'AssignmentsController.GetDetail', 'AssignmentDetailLoader.GetDetailAsync', 'פרטי חלוקה מלאים.'],
  ['PUT', '/api/assignments/{assignmentId}', 'AssignmentsController.Update', 'AssignmentEditorService.UpdateAssignmentAsync', 'עדכון שם והגדרות חלוקה.'],
  ['GET', '/api/assignments/template', 'AssignmentImportsController.DownloadTemplate', 'ParticipantsExcelTemplateGenerator.CreateTemplateBytes', 'הורדת תבנית Excel.'],
  ['POST', '/api/assignments/import', 'AssignmentImportsController.Import', 'AssignmentSingleSheetImporter.ImportAsync', 'ייבוא חלוקה מקובץ Excel.'],
  ['POST', '/api/assignments/create-from-participants', 'AssignmentImportsController.CreateFromParticipants', 'AssignmentSingleSheetImporter.CreateFromParticipantsAsync', 'יצירת חלוקה מרשימת משתתפים JSON.'],
  ['GET', '/api/assignments/{assignmentId}/participants', 'AssignmentParticipantsController.GetParticipants', 'AssignmentParticipantsLoader.GetParticipantsAsync', 'רשימת משתתפים וסיווגים לחלוקה.'],
  ['POST', '/api/assignments/{assignmentId}/participants', 'AssignmentParticipantsController.AddParticipant', 'AssignmentEditorService.AddParticipantAsync', 'הוספת משתתף לחלוקה.'],
  ['PUT', '/api/assignments/{assignmentId}/participants/{identity}', 'AssignmentParticipantsController.UpdateParticipant', 'AssignmentEditorService.UpdateParticipantAsync', 'עדכון משתתף קיים.'],
  ['DELETE', '/api/assignments/{assignmentId}/participants/{identity}', 'AssignmentParticipantsController.DeleteParticipant', 'AssignmentEditorService.DeleteParticipantAsync', 'מחיקת משתתף.'],
  ['POST', '/api/assignments/{assignmentId}/constraints/mandatory-pairs', 'AssignmentConstraintsController.AddMandatoryPair', 'AssignmentEditorService.AddMandatoryPairAsync', 'הוספת זוג שחייב להיות יחד.'],
  ['DELETE', '/api/assignments/{assignmentId}/constraints/mandatory-pairs/{constraintId}', 'AssignmentConstraintsController.DeleteMandatoryPair', 'AssignmentEditorService.DeleteMandatoryPairAsync', 'מחיקת זוג חובה.'],
  ['POST', '/api/assignments/{assignmentId}/constraints/forbidden-pairs', 'AssignmentConstraintsController.AddForbiddenPair', 'AssignmentEditorService.AddForbiddenPairAsync', 'הוספת זוג שאסור להיות יחד.'],
  ['DELETE', '/api/assignments/{assignmentId}/constraints/forbidden-pairs/{constraintId}', 'AssignmentConstraintsController.DeleteForbiddenPair', 'AssignmentEditorService.DeleteForbiddenPairAsync', 'מחיקת זוג איסור.'],
  ['POST', '/api/assignments/{assignmentId}/constraints/classification', 'AssignmentConstraintsController.AddClassificationConstraint', 'AssignmentEditorService.AddClassificationConstraintAsync', 'הוספת כלל איזון/הפרדה לפי סיווג.'],
  ['DELETE', '/api/assignments/{assignmentId}/constraints/classification/{dimensionCode}', 'AssignmentConstraintsController.DeleteClassificationConstraint', 'AssignmentEditorService.DeleteClassificationConstraintAsync', 'מחיקת כלל סיווג.'],
  ['POST', '/api/assignments/{assignmentId}/validate', 'AssignmentValidationController.ValidatePlacement', 'AssignmentInitialPlacementValidator.ValidateAsync', 'הרצת אימות ושיבוץ ראשוני ושמירת תוצאה.'],
  ['GET', '/api/assignments/{assignmentId}/participants/{participantId}/explanation', 'AssignmentExplanationsController.GetParticipantExplanation', 'AssignmentExplanationLoader.GetExplanationAsync', 'הסבר שיבוץ למשתתף.'],
  ['POST', '/api/assignments/{assignmentId}/manual-move/preview', 'AssignmentManualMovesController.Preview', 'AssignmentManualMoveService.PreviewAsync', 'תצוגה מקדימה להזזה/החלפה ידנית.'],
  ['POST', '/api/assignments/{assignmentId}/manual-move/apply', 'AssignmentManualMovesController.Apply', 'AssignmentManualMoveService.ApplyAsync', 'שמירת הזזה/החלפה ידנית.'],
  ['POST', '/api/v1/solver/jobs', 'SolverJobsController.SubmitJob', 'SolverJobProcessor.Submit', 'שליחת עבודת Solver חיצונית.'],
  ['GET', '/api/v1/solver/jobs/{jobId}', 'SolverJobsController.GetJobStatus', 'ISolverJobStore.TryGet', 'בדיקת סטטוס עבודת Solver.'],
  ['DELETE', '/api/v1/solver/jobs/{jobId}', 'SolverJobsController.CancelJob', 'SolverJobProcessor.TryCancel', 'ביטול עבודת Solver.'],
]

const serverLayers = [
  {
    layer: 'MyProject.API/Auth',
    purpose: 'כניסה, רישום, JWT וזיהוי המנהל המחובר.',
    items: [
      ['AuthService', 'AuthenticateAsync, RegisterAsync, TryNormalizeEmail, BuildDisplayNameFromEmail', 'אימות סיסמה, יצירת מנהל ושמירת hash.'],
      ['JwtTokenService', 'CreateToken', 'יוצר JWT חתום עם מזהה מנהל, מייל ושם תצוגה.'],
      ['ManagerUserExtensions', 'GetManagerId', 'מוציא managerId מה-claims בבקשות מוגנות.'],
    ],
  },
  {
    layer: 'MyProject.API/Placement',
    purpose: 'שירותי API עסקיים שמחברים בין Controllers למסד, לאלגוריתם ול-DTO.',
    items: [
      ['AssignmentPlacementLoader', 'ListAssignmentsAsync, AssignmentBelongsToManagerAsync, LoadInputAsync', 'טעינת רשימת חלוקות וקלט מלא לאלגוריתם.'],
      ['AssignmentDetailLoader', 'GetDetailAsync, BuildSettings, LoadMandatoryPairsAsync, LoadForbiddenPairsAsync, LoadClassificationConstraintsAsync, ParsePlacementGroups', 'בניית אובייקט פרטי חלוקה מלא לתצוגה.'],
      ['AssignmentParticipantsLoader', 'GetParticipantsAsync', 'טעינת משתתפים, סיווגים והעדפות למסך משתתפים.'],
      ['AssignmentSingleSheetImporter', 'ImportAsync, CreateFromParticipantsAsync, TryNormalizeIdentity', 'יצירת חלוקה מקובץ Excel או מרשימת משתתפים.'],
      ['AssignmentEditorService', 'UpdateAssignmentAsync, AddParticipantAsync, UpdateParticipantAsync, DeleteParticipantAsync, AddMandatoryPairAsync, AddForbiddenPairAsync, DeleteMandatoryPairAsync, DeleteForbiddenPairAsync, AddClassificationConstraintAsync, DeleteClassificationConstraintAsync', 'כל פעולות העריכה של חלוקה, משתתפים ואילוצים.'],
      ['AssignmentInitialPlacementValidator', 'ValidateAsync, ApplyResult, ApplyFailure, SerializeErrors', 'מריץ חלוקה ראשונית, שומר קבוצות, סטטוס, שגיאות וציונים.'],
      ['AssignmentPlacementRunner', 'RunAndImprove', 'מריץ Initial Placement ואז שיפור Local Search.'],
      ['AssignmentExplanationLoader', 'GetExplanationAsync, LoadDisplayNamesByIdentityAsync', 'טוען נתונים ומייצר DTO להסבר שיבוץ.'],
      ['AssignmentManualMoveService', 'PreviewAsync, ApplyAsync, SaveAsync, TryBuildMove', 'בדיקה ושמירה של העברה/החלפה ידנית.'],
      ['PlacementGroupSerialization', 'SerializeGroups, DeserializeToAssignment', 'שומר ומחזיר קבוצות שיבוץ כ-JSON.'],
    ],
  },
  {
    layer: 'MyProject.API/Placement/Excel',
    purpose: 'קריאה, ולידציה ויצירת תבנית Excel.',
    items: [
      ['ParticipantsExcelTemplateGenerator', 'CreateTemplateBytes', 'יוצר קובץ תבנית להורדה.'],
      ['ParticipantsExcelWorkbookReader', 'קריאת workbook', 'קורא גיליונות Excel למבני ביניים.'],
      ['ParticipantsExcelValidator', 'ולידציית Excel', 'בודק עמודות, נתונים, כפילויות וקשרים.'],
      ['ParticipantPairNormalizer', 'נרמול זוגות', 'מנרמל זוגות חובה/איסור כדי למנוע כפילויות וסדר שונה.'],
      ['ParticipantsSheetColumnDefinitions, ParticipantsSheetSchema', 'הגדרת עמודות', 'מרכזים את מבנה הגיליון והעמודות הנדרשות.'],
    ],
  },
  {
    layer: 'MyProject.BL/Logic',
    purpose: 'חוקים עסקיים: בדיקת חוקיות וחישוב ציון.',
    items: [
      ['ConstraintEngine', 'IsValid, ValidateGroupSize, ValidateGroupCount, ValidateMandatoryPairs, ValidateForbiddenPairs, ValidateClassificationProportionalBalance, ValidateClassificationHomogeneousGroup', 'בודק אם חלוקה עומדת באילוצים.'],
      ['ScoringManager', 'CalculateScore', 'מרכז חישוב ציון לחלוקה.'],
      ['SocialConnectionScorer', 'Calculate, BuildParticipantGroupLookup, PreferenceRankToScore', 'נותן ניקוד לפי העדפות חברתיות.'],
      ['IsolationPenaltyEvaluator', 'Evaluate', 'מחשב קנס על משתתפים מבודדים חברתית.'],
    ],
  },
  {
    layer: 'MyProject.BL/Algorithm/InitialPlacement',
    purpose: 'בניית שיבוץ ראשוני חוקי ככל האפשר.',
    items: [
      ['InitialPlacementOrchestrator', 'Orchestrate/Run pipeline', 'מתזמר בדיקת היתכנות, בחירת אסטרטגיה, Greedy, Solver ו-repair.'],
      ['FeasibilityPreChecker', 'Check, ValidateInputShape, CheckCapacity, CheckDirectPairContradictions, CheckForbiddenPairsInsideMandatoryUnits', 'מזהה בעיות בסיסיות לפני ניסיון חלוקה.'],
      ['MandatoryGroupBuilder', 'Build', 'מאחד זוגות חובה ליחידות שחייבות לזוז יחד.'],
      ['GreedyPlacementBuilder', 'TryBuild, ResolveGroupCount, ResolveCapacities, FindGroupForUnit, BuildGroups', 'בונה חלוקה התחלתית בצורה חמדנית.'],
      ['GreedyGroupCandidateScorer', 'ScoreCandidate, ScoreOutgoingPreferences, ScoreIncomingPreferences, ScoreCapacityShape', 'נותן ניקוד לקבוצה מועמדת עבור יחידת שיבוץ.'],
      ['LocalRepairEngine', 'TryRepair, TryApplyOneUnitLevelOperation, CanMoveUnit, CanSwapUnits, IsValidCandidate', 'מתקן הפרות אחרי Greedy באמצעות הזזות והחלפות יחידות.'],
      ['ProblemDifficultyAnalyzer', 'Analyze', 'מעריך קושי כדי לבחור אסטרטגיה מתאימה.'],
      ['InitialPlacementResult', 'Success, InfeasiblePreCheck, BuildFailed, RepairFailed, SuccessViaSolver, SolverFailed, UnknownTimeout', 'מייצג תוצאת שיבוץ ראשוני.'],
      ['InitialPlacementUserMessages', 'ForDisplay, InfeasibleWithDetails', 'מתרגם תוצאות ושגיאות להודעות משתמש.'],
    ],
  },
  {
    layer: 'MyProject.BL/Algorithm/InitialPlacement/Solver',
    purpose: 'חיבור לפותר חיצוני ותרגום נתונים אליו וממנו.',
    items: [
      ['SolverInputBuilder', 'Build, TryBuild, TryBuildPlacementUnits, TryBuildGroups, BuildForbiddenUnitPairs', 'ממיר קלט פנימי לבקשת Solver.'],
      ['SolverTranslationValidator', 'Validate, TryValidate', 'בודק שהתרגום ל-Solver תקין.'],
      ['ExternalSolverClient', 'SolveAsync, MapWireStatus, CreateFailedResponse, Dispose', 'שולח עבודה לשירות Solver ומבצע polling עד תוצאה.'],
      ['ExternalSolverFallback', 'TrySolve', 'מפעיל Solver כחלופה כאשר האלגוריתם המקומי מתקשה.'],
      ['SolverResultMapper', 'Map, TryMapAssignment, TryResolveUnitGroupAssignments', 'ממיר תוצאת Solver חזרה ל-Assignment פנימי.'],
      ['SolverJobWireMapper', 'ToSubmitWire', 'ממיר בקשת Solver לפורמט HTTP.'],
    ],
  },
  {
    layer: 'MyProject.BL/Algorithm/LocalSearch',
    purpose: 'שיפור חלוקה קיימת אחרי שיבוץ ראשוני.',
    items: [
      ['RuntimeDataBuilder', 'Build snapshot and indexes', 'בונה נתוני ריצה מהירים לחיפוש מקומי.'],
      ['ParticipantPreferenceIndex', 'Create, GetPreferredByParticipant, GetParticipantsWhoPrefer, IsPreferredBy, GetPreferenceRank', 'אינדקס העדפות מהיר לפי משתתפים.'],
      ['MutualPreferenceIndex', 'Create, AreMutual, GetMutualPreferences', 'מזהה העדפות הדדיות.'],
      ['FriendClusterIndex', 'Create, GetClusterOfParticipant, GetClusters, IsSameFriendCluster', 'מזהה אשכולות חברתיים.'],
      ['SwapMoveGenerator', 'Generate', 'מייצר מועמדי החלפה.'],
      ['IsolatedParticipantStrategy, NearMissStrategy, LowScoreGroupStrategy, LowContributionStrategy, ControlledRandomStrategy', 'Generate', 'אסטרטגיות למציאת מועמדי שיפור.'],
      ['CandidateDeduplicator', 'Deduplicate', 'מסיר מועמדים כפולים.'],
      ['MoveEvaluator', 'Evaluate', 'מעריך שינוי ציון וחוקיות של מהלך.'],
      ['MoveEvaluationBatch', 'Evaluate batch', 'מעריך קבוצת מועמדים.'],
      ['BestImprovementSearchStrategy', 'Choose/Select decision', 'בוחר את המהלך הטוב ביותר.'],
      ['MoveExecutor', 'Execute', 'מיישם מהלך על מצב החלוקה.'],
      ['LocalSearchEngine', 'Improve, MapStopReason', 'לולאת שיפור: יצירת מועמדים, הערכה, ביצוע, עצירה.'],
      ['SplitClusterRebalanceStrategy', 'Search rebalance', 'מחפש איזון קבוצות בלי לפרק יתר על המידה קשרים חברתיים.'],
      ['GroupRebalanceEvaluator', 'Evaluate', 'בודק מועמדי איזון קבוצות.'],
      ['AssignmentImprovementOrchestrator', 'Improve', 'מחבר Local Search עם איזון קבוצות ומחזיר תוצאת שיפור.'],
    ],
  },
  {
    layer: 'MyProject.BL/ManualMoves and Transparency',
    purpose: 'שינויים ידניים והסברים למשתמש.',
    items: [
      ['ManualMove', 'Transfer, Swap', 'Value object לבקשת העברה או החלפה.'],
      ['ManualMoveEvaluator', 'Evaluate, BuildTransfer, BuildSwap, MapBrokenConstraint, ComputeScore', 'בודק מהלך ידני, אילוצים שבורים וציון אחרי שינוי.'],
      ['AssignmentExplanationService', 'ExplainParticipantPlacement, EvaluateTransferAlternative, EvaluateSwapAlternatives, BuildCurrentGroupReasons, ComputeParticipantScorePercent', 'מסביר למה משתתף שובץ ומציע חלופות.'],
    ],
  },
  {
    layer: 'MyProject.Data',
    purpose: 'מסד נתונים, Entity Framework, מיפוי בין מודלי DB למודלי Core וייבוא.',
    items: [
      ['ApplicationDbContext', 'DbSet and model configuration', 'מגדיר טבלאות וקשרים במסד.'],
      ['ServiceCollectionExtensions', 'AddMyProjectData', 'רישום שכבת Data ל-DI.'],
      ['DevelopmentDataSeeder', 'SeedAsync', 'יצירת נתוני פיתוח.'],
      ['ParticipantMapper', 'MapToCoreParticipant, CreateParticipantIdentityLookup, MapPreferences', 'ממיר משתתפים מהמסד למודל האלגוריתם.'],
      ['ConstraintMapper', 'MapMandatoryPairs, MapForbiddenPairs, MapGroupSizeConstraints, MapGroupCountConstraint, MapClassificationConstraints', 'ממיר אילוצים מהמסד לאובייקטי Core.'],
      ['ClassificationCatalog', 'GetDimensionCode, GetLevelCode, GetLevelCodesForDimension', 'גישה מהירה לקודי סיווג.'],
      ['ClassificationCatalogHelper', 'LoadDimensionLookupAsync, GetOrCreateDimensionAsync, GetOrCreateLevelIdAsync', 'יצירה וטעינה של מימדי ורמות סיווג.'],
      ['ExcelSheetStyling', 'ApplyHeaderRow', 'עיצוב כותרות בגיליונות Excel.'],
    ],
  },
  {
    layer: 'MyProject.Core',
    purpose: 'מודל דומיין נקי: ישויות, אילוצים ו-value objects.',
    items: [
      ['Entities', 'Assignment, Group, Participant, Preference', 'ייצוג פנימי של חלוקה, קבוצות, משתתפים והעדפות.'],
      ['Constraints', 'GroupSizeConstraint, GroupCountConstraint, MandatoryPairConstraint, ForbiddenPairConstraint, Classification constraints', 'כללי חוקיות שיבוץ.'],
      ['ValueObjects', 'AssignmentId, ParticipantId, GroupId, Score, Penalty, PreferenceWeight, Classification codes', 'טיפוסים חזקים לערכים מרכזיים.'],
      ['Services interfaces', 'IAssignmentValidator, IScoreCalculator', 'חוזים לשירותי בדיקה וניקוד.'],
    ],
  },
  {
    layer: 'MyProject.SolverService',
    purpose: 'שירות חיצוני לפתרון אילוצים בעזרת CP-SAT.',
    items: [
      ['SolverJobsController', 'SubmitJob, GetJobStatus, CancelJob', 'API לעבודות Solver.'],
      ['SolverJobProcessor', 'Submit, ProcessJob, TryCancel', 'ניהול תור עבודות והרצת Solver ברקע.'],
      ['InMemorySolverJobStore', 'Add, TryGet, Update', 'שמירת סטטוס עבודות בזיכרון.'],
      ['SolverJobRequestValidator', 'Validate', 'בדיקת תקינות בקשת Solver.'],
      ['CpSatPlacementSolver', 'Solve, AddClassificationConstraints, AddHomogeneousConstraint, AddProportionalConstraint, MapResult', 'בניית מודל CP-SAT והחזרת שיבוץ יחידות לקבוצות.'],
    ],
  },
]

const flows = [
  {
    title: 'התחברות',
    steps: [
      'LoginPage.handleSubmit שולח login/register.',
      'authService קורא ל-/api/auth/login או /api/auth/register.',
      'AuthController מפעיל AuthService ו-JwtTokenService.',
      'הלקוח שומר JWT דרך saveAuthSession.',
      'ProtectedRoute מאפשר כניסה למסכים המוגנים.',
    ],
  },
  {
    title: 'יצירת חלוקה מ-Excel',
    steps: [
      'CreateAssignmentPage.handleImport בודק הגדרות ושולח FormData.',
      'AssignmentImportsController.Import בודק קובץ ומעביר stream ל-AssignmentSingleSheetImporter.',
      'שכבת Excel קוראת ומאמתת את הגיליון.',
      'הנתונים נשמרים במסד כ-Assignment, Participants, Preferences ו-Constraints.',
      'finishAssignmentCreation מריץ validateAssignment כדי ליצור שיבוץ ראשוני.',
    ],
  },
  {
    title: 'אימות ושיבוץ',
    steps: [
      'AssignmentDetailPage.handleValidate קורא POST /api/assignments/{id}/validate.',
      'AssignmentValidationController מפעיל AssignmentInitialPlacementValidator.',
      'AssignmentPlacementLoader.LoadInputAsync בונה InitialPlacementInput.',
      'AssignmentPlacementRunner.RunAndImprove מריץ InitialPlacement ואז LocalSearch.',
      'התוצאה נשמרת כקבוצות JSON, סטטוס, שגיאות וציונים.',
    ],
  },
  {
    title: 'עריכת משתתפים ואילוצים',
    steps: [
      'הטאבים AssignmentParticipantsTab ו-AssignmentConstraintsTab שולחים פעולה ל-AssignmentDetailPage.',
      'assignmentDetailService קורא ל-endpoint המתאים.',
      'AssignmentEditorService מבצע ולידציה, עדכון DB ואיפוס מצב אימות אם צריך.',
      'FinishWithValidationAsync מחזיר AssignmentDetailDto מעודכן למסך.',
    ],
  },
  {
    title: 'הסבר שיבוץ ושינוי ידני',
    steps: [
      'PlacementResult פותח ParticipantExplanationDialog עבור משתתף.',
      'fetchParticipantExplanation קורא ל-AssignmentExplanationLoader.',
      'AssignmentExplanationService מחשב סיבות וחלופות.',
      'ManualMoveDialog או ApplyPanel שולחים preview/apply.',
      'AssignmentManualMoveService ו-ManualMoveEvaluator בודקים אילוצים וציון ושומרים אם מותר.',
    ],
  },
]

const dataModel = [
  ['Manager', 'מנהל מערכת. כולל email, name, password hash וקשר לחלוקות.'],
  ['Assignment', 'חלוקה אחת: שם, סטטוס אימות, שגיאות, ציוני שיבוץ וקבוצות שמורות.'],
  ['Participant', 'משתתף גלובלי לפי תעודת זהות ושם תצוגה.'],
  ['ParticipantAssignment', 'קישור בין משתתף לחלוקה מסוימת.'],
  ['SocialPreference', 'העדפה חברתית מדורגת בין משתתפים בתוך חלוקה.'],
  ['MandatoryPairConstraint', 'אילוץ שני משתתפים חייבים להיות יחד.'],
  ['ForbiddenPairConstraint', 'אילוץ שני משתתפים אסור שיהיו יחד.'],
  ['GroupCountConstraint', 'מינימום/מקסימום מספר קבוצות.'],
  ['GroupSizeConstraint', 'מינימום/מקסימום גודל קבוצה.'],
  ['ClassificationDimension', 'מימד סיווג, למשל מגמה/רמה/מין לפי קוד.'],
  ['ClassificationLevel', 'ערך בתוך מימד סיווג.'],
  ['ParticipantClassification', 'שיוך משתתף לרמת סיווג בתוך מימד.'],
  ['AssignmentClassificationConstraint', 'כלל איזון או הפרדה לפי מימד סיווג.'],
  ['AssignmentScoreBreakdown', 'פירוק ציוני שיבוץ.'],
  ['AssignmentConflict', 'קונפליקטים/בעיות שנמצאו בשיבוץ.'],
  ['BestSolutionArchive', 'שמירת פתרונות טובים/ארכיון פתרונות.'],
]

function Section({
  title,
  children,
}: {
  title: string
  children: ReactNode
}) {
  return (
    <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <h2 className="text-xl font-bold text-slate-900">{title}</h2>
      <div className="mt-4">{children}</div>
    </section>
  )
}

function DataTable({
  headers,
  rows,
}: {
  headers: string[]
  rows: string[][]
}) {
  return (
    <div className="overflow-x-auto">
      <table className="min-w-full border-collapse text-sm">
        <thead>
          <tr className="border-b border-slate-200 bg-slate-50 text-right text-slate-700">
            {headers.map((header) => (
              <th key={header} className="whitespace-nowrap px-3 py-2 font-semibold">
                {header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {rows.map((row) => (
            <tr key={row.join('|')} className="border-b border-slate-100 align-top last:border-0">
              {row.map((cell, index) => (
                <td key={`${row[0]}-${index}`} className="px-3 py-2 text-slate-700">
                  {index === 0 || cell.includes('/') || cell.includes('.') ? (
                    <code className="rounded bg-slate-100 px-1.5 py-0.5 text-xs text-slate-800">
                      {cell}
                    </code>
                  ) : (
                    cell
                  )}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function BulletList({ items }: { items: string[] }) {
  return (
    <ul className="list-disc space-y-1 pr-5 text-sm text-slate-700">
      {items.map((item) => (
        <li key={item}>{item}</li>
      ))}
    </ul>
  )
}

export function ProjectMapPage() {
  return (
    <AppShell wide>
      <div dir="rtl" className="space-y-6">
        <header className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <p className="text-sm font-medium text-indigo-700">דף עזר להגשת הפרויקט</p>
          <h1 className="mt-2 text-3xl font-bold text-slate-950">מפת הפרויקט המלאה</h1>
          <p className="mt-3 max-w-4xl text-slate-600">
            הדף הזה מרכז את הניתוב, המסכים, הפונקציות, קריאות ה-API, שכבות השרת,
            האלגוריתם והמודלים המרכזיים. הוא מיועד להצגה מהירה וברורה בזמן ההגשה.
          </p>
        </header>

        <Section title="תקציר שכבות">
          <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
            {[
              ['Client', 'React + Vite. דפים, קומפוננטות, context ושירותי fetch.'],
              ['API', '.NET Controllers. קבלת בקשות, הרשאות ו-DTO.'],
              ['BL/Core', 'אלגוריתם שיבוץ, חוקים, ניקוד, חיפוש מקומי והסברים.'],
              ['Data/Solver', 'Entity Framework, מיפוי למסד, Excel ושירות CP-SAT.'],
            ].map(([title, text]) => (
              <div key={title} className="rounded-xl border border-slate-200 bg-slate-50 p-4">
                <h3 className="font-semibold text-slate-900">{title}</h3>
                <p className="mt-2 text-sm text-slate-600">{text}</p>
              </div>
            ))}
          </div>
        </Section>

        <Section title="ניתוב מלא בצד לקוח">
          <DataTable
            headers={['נתיב', 'גישה', 'דף', 'קובץ', 'מטרה', 'פונקציות מרכזיות', 'API']}
            rows={clientRoutes.map((route) => [
              route.path,
              route.access,
              route.page,
              route.file,
              route.purpose,
              route.mainFunctions,
              route.api,
            ])}
          />
        </Section>

        <Section title="פונקציות וקבצי Frontend לפי נושאים">
          <div className="space-y-6">
            {frontEndFiles.map((group) => (
              <div key={group.topic}>
                <h3 className="mb-2 text-lg font-semibold text-slate-900">{group.topic}</h3>
                <DataTable headers={['קובץ', 'פונקציה/קומפוננטה', 'מטרה']} rows={group.items} />
              </div>
            ))}
          </div>
        </Section>

        <Section title="כתובות API ובקרים">
          <DataTable
            headers={['Method', 'URL', 'Controller.Action', 'שירות מופעל', 'מטרה']}
            rows={apiRoutes}
          />
        </Section>

        <Section title="שכבות שרת, מחלקות ופונקציות">
          <div className="space-y-6">
            {serverLayers.map((layer) => (
              <div key={layer.layer}>
                <div className="mb-2">
                  <h3 className="text-lg font-semibold text-slate-900">{layer.layer}</h3>
                  <p className="text-sm text-slate-600">{layer.purpose}</p>
                </div>
                <DataTable headers={['מחלקה/תחום', 'פונקציות מרכזיות', 'מטרה']} rows={layer.items} />
              </div>
            ))}
          </div>
        </Section>

        <Section title="זרימות עבודה מרכזיות">
          <div className="grid gap-4 lg:grid-cols-2">
            {flows.map((flow) => (
              <article key={flow.title} className="rounded-xl border border-slate-200 bg-slate-50 p-4">
                <h3 className="font-semibold text-slate-900">{flow.title}</h3>
                <div className="mt-2">
                  <BulletList items={flow.steps} />
                </div>
              </article>
            ))}
          </div>
        </Section>

        <Section title="מודל נתונים מרכזי">
          <DataTable headers={['מודל', 'תפקיד']} rows={dataModel} />
        </Section>

        <Section title="קבצי פרויקט חשובים להגשה">
          <DataTable
            headers={['קובץ/תיקייה', 'מה יש שם']}
            rows={[
              ['myproject-client/src/pages', 'כל מסכי React שהמשתמש רואה.'],
              ['myproject-client/src/components', 'קומפוננטות UI חוזרות: טבלאות, טאבים, דיאלוגים וטפסים.'],
              ['myproject-client/src/services', 'כל הקריאות מהלקוח ל-API.'],
              ['MyProject.API/Controllers', 'בקרי HTTP של מערכת החלוקות.'],
              ['MyProject.API/Placement', 'שירותי API עסקיים, DTO, ייבוא Excel ועריכת חלוקות.'],
              ['MyProject.BL/Algorithm', 'ליבת אלגוריתם השיבוץ והשיפור.'],
              ['MyProject.BL/Logic', 'חוקיות אילוצים וניקוד חלוקה.'],
              ['MyProject.BL/Transparency', 'הסבר שיבוץ למשתתף.'],
              ['MyProject.BL/ManualMoves', 'בדיקה וביצוע של שינויים ידניים.'],
              ['MyProject.Core/Domain', 'מודל דומיין נקי, אילוצים ו-value objects.'],
              ['MyProject.Data', 'מסד נתונים, מודלי EF, migrations ומיפוי.'],
              ['MyProject.SolverService', 'שירות Solver חיצוני לעבודות CP-SAT.'],
            ]}
          />
        </Section>
      </div>
    </AppShell>
  )
}
