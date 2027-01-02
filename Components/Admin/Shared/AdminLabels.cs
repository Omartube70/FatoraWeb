namespace SeeCash.Components.Admin.Shared;

/// <summary>Arabic texts for the raw values the license server sends (shared by the dashboard, the devices page and the log).</summary>
public static class AdminLabels
{
    private static readonly Dictionary<string, string> Actions = new()
    {
        ["AdminLogin"] = "تسجيل دخول المدير",
        ["CreateClient"] = "إنشاء عميل",
        ["UpdateClient"] = "تعديل عميل",
        ["BlockClient"] = "حظر عميل",
        ["UnblockClient"] = "إلغاء حظر عميل",
        ["CreateLicense"] = "إنشاء ترخيص",
        ["UpdateLicense"] = "تعديل ترخيص",
        ["ActivateLicense"] = "تفعيل ترخيص",
        ["SuspendLicense"] = "إيقاف ترخيص",
        ["RevokeLicense"] = "إلغاء ترخيص",
        ["RenewLicense"] = "تجديد ترخيص",
        ["DeactivateDevice"] = "إلغاء تفعيل جهاز",
        ["ValidateLicense"] = "تحقق من ترخيص",
        ["ActivateDevice"] = "تفعيل جهاز",
        ["CreatePlan"] = "إنشاء باقة",
        ["UpdatePlan"] = "تعديل باقة",
        ["DeactivatePlan"] = "تعطيل باقة",
        ["ClientSelfRegister"] = "تسجيل عميل ذاتي",
        ["ChangeAdminPassword"] = "تغيير كلمة مرور المدير",
        ["ExpiryNotificationSent"] = "إشعار قرب الانتهاء",
        ["SyncDeviceRegistered"] = "ربط جهاز بالمزامنة",
        ["SyncUserLogin"] = "دخول مستخدم عبر المزامنة",
        ["SyncUpload"] = "رفع بيانات مزامنة",
        ["SyncDownload"] = "تنزيل بيانات مزامنة",
        ["SyncConflict"] = "تعارض مزامنة",
        ["SyncConflictResolved"] = "حل تعارض مزامنة",
        ["SyncDeviceDisabled"] = "إيقاف جهاز مزامنة",
        ["SyncDeviceEnabled"] = "تشغيل جهاز مزامنة",
        ["SyncBootstrap"] = "تهيئة مستخدمي المحل",
        ["SyncDeviceLinked"] = "ربط جهاز بالإيميل أو بكود",
        ["SyncTrustedSignIn"] = "دخول جهاز موثوق",
        ["SyncDeviceRenamed"] = "تغيير اسم جهاز مزامنة",
        ["SyncDeviceTrustRevoked"] = "تسجيل خروج جهاز مزامنة",
        ["SyncDeviceRemoved"] = "إزالة جهاز من المزامنة",
        ["SyncDeviceForgotten"] = "نسيان جهاز مزامنة محذوف",
        ["SyncDeviceResyncRequested"] = "طلب مزامنة كاملة من جهاز",
        ["SyncDevicePurged"] = "تنظيف سجل مزامنة جهاز",
        ["SyncInviteCreated"] = "إنشاء كود ربط جهاز",
        ["SyncInviteRevoked"] = "إلغاء كود ربط جهاز",
        ["SyncLinkPolicyChanged"] = "تغيير سياسة ربط الأجهزة للمحل",
        ["SyncLinkRefused"] = "رفض ربط جهاز",
        ["DeleteClient"] = "حذف عميل نهائيًا",
        ["DeleteLicense"] = "حذف ترخيص نهائيًا",
        ["DeleteActivation"] = "حذف تفعيل جهاز نهائيًا",
        ["AccountDeletionRequested"] = "طلب حذف حساب من التطبيق",
        ["AccountDeletionDismissed"] = "إغلاق طلب حذف حساب",
        ["SupportPaymentAdded"] = "دفعة دعم فني",
        ["SupportPaymentDeleted"] = "حذف دفعة دعم فني",
        ["SupportPriceChanged"] = "تغيير سعر الدعم الفني",
        ["StoreRequested"] = "طلب موقع لمحل",
        ["StoreAccepted"] = "الموافقة على موقع محل",
        ["StoreRefused"] = "رفض طلب موقع محل",
        ["StoreStopped"] = "إيقاف موقع محل",
        ["ClientOtpShown"] = "عرض كود دخول عميل",
        ["ClientSubscriptionChanged"] = "تعديل اشتراكات عميل",
    };

    public static string Action(string action) => Actions.TryGetValue(action, out var label) ? label : action;

    /// <summary>blue | teal | amber | sky | rose — the avatar tone of an audit-log action.</summary>
    public static string ActionTone(string action) => action switch
    {
        "BlockClient" or "RevokeLicense" or "DeactivateDevice" or "DeactivatePlan" or "SyncDeviceDisabled"
            or "DeleteClient" or "DeleteLicense" or "DeleteActivation" or "AccountDeletionRequested"
            or "SyncDeviceRemoved" or "SyncDeviceForgotten" or "SyncDeviceTrustRevoked" or "SyncLinkRefused"
            or "StoreRefused" or "StoreStopped" => "rose",
        "SuspendLicense" or "SyncConflict" or "ExpiryNotificationSent"
            or "ClientOtpShown" or "SyncDevicePurged" or "SyncLinkPolicyChanged" or "SyncDeviceResyncRequested" or "SyncInviteRevoked" => "amber",
        "UnblockClient" or "ActivateLicense" or "ActivateDevice" or "CreatePlan" or "RenewLicense"
            or "CreateClient" or "CreateLicense" or "SyncDeviceRegistered" or "SyncDeviceEnabled" or "ClientSelfRegister"
            or "SyncDeviceLinked" or "SyncInviteCreated" or "SyncDeviceRenamed" or "StoreAccepted" => "teal",
        "AdminLogin" or "SyncUserLogin" or "SyncTrustedSignIn" => "sky",
        _ => "blue"
    };

    public static string Platform(string platform) => platform switch
    {
        "Desktop" => "ويندوز",
        "Mobile" => "موبايل",
        "Both" => "ويندوز + موبايل",
        _ => platform
    };

    public static string LicenseStatus(string status) => status switch
    {
        "Active" => "نشطة",
        "Pending" => "قيد الانتظار",
        "Expired" => "منتهية",
        "Suspended" => "موقوفة",
        "Revoked" => "ملغاة",
        _ => status
    };

    public static string DeviceStatus(string status) => status switch
    {
        "Active" => "نشط",
        "Inactive" => "غير نشط",
        "Revoked" => "ملغي",
        _ => status
    };

    public static string RequestKind(string kind) => kind switch
    {
        "License" => "التراخيص والتفعيل",
        "Sync" => "المزامنة",
        "Admin" => "لوحة الإدارة",
        "Other" => "أخرى",
        _ => kind
    };

    // ─── sync ───────────────────────────────────────────────────────────────

    private static readonly Dictionary<string, string> EntityTypes = new()
    {
        ["Product"] = "منتج", ["Category"] = "تصنيف", ["Customer"] = "عميل", ["User"] = "مستخدم", ["Invoice"] = "فاتورة بيع",
        ["StockMovement"] = "حركة مخزون", ["Unit"] = "وحدة", ["PriceLevel"] = "مستوى سعر", ["Location"] = "موقع / مخزن", ["OrderType"] = "نوع طلب",
        ["Supplier"] = "مورد", ["ProductSupplier"] = "مورد منتج", ["SupplierTransaction"] = "حركة مورد", ["Employee"] = "موظف",
        ["EmployeeAdvance"] = "سلفة موظف", ["Attendance"] = "حضور", ["DeliveryDriver"] = "مندوب توصيل", ["DeliveryOrder"] = "طلب توصيل",
        ["TakeAwayOrder"] = "طلب سفري", ["RestaurantTable"] = "طاولة", ["DineInOrder"] = "طلب صالة", ["DineInOrderItem"] = "صنف طلب صالة",
        ["Promotion"] = "عرض", ["PromotionItem"] = "صنف عرض", ["PromotionUsage"] = "استخدام عرض", ["Recipe"] = "وصفة", ["RecipeItem"] = "مكوّن وصفة",
        ["ProductBarcode"] = "باركود منتج", ["PurchaseInvoice"] = "فاتورة شراء", ["PurchaseInvoiceItem"] = "صنف فاتورة شراء", ["Expense"] = "مصروف",
        ["Installment"] = "قسط", ["InstallmentPayment"] = "دفعة قسط", ["EWalletAccount"] = "حساب محفظة", ["EWalletTransaction"] = "حركة محفظة",
        ["EWalletLoan"] = "سلفة محفظة", ["EWalletLoanPayment"] = "سداد سلفة محفظة", ["MaintenanceContract"] = "عقد صيانة",
        ["MaintenancePayment"] = "دفعة صيانة", ["SalesReturn"] = "مرتجع", ["Shift"] = "وردية", ["ShiftCashMovement"] = "حركة نقدية بالوردية",
        ["StockTransfer"] = "تحويل مخزون", ["StockTransferItem"] = "صنف تحويل", ["StockCount"] = "جرد", ["StockCountItem"] = "صنف جرد",
    };

    /// <summary>Every record type the server accepts, for the filter lists (value, Arabic label).</summary>
    public static IEnumerable<KeyValuePair<string, string>> AllEntityTypes => EntityTypes;

    public static string SyncEntity(string type) => EntityTypes.TryGetValue(type, out var label) ? label : type;

    public static string SyncOperation(string operation) => operation switch
    {
        "Create" => "إضافة",
        "Update" => "تعديل",
        "Delete" => "حذف",
        "Delta" => "تغيير رصيد",
        _ => operation
    };

    public static string SyncOperationTone(string operation) => operation switch
    {
        "Create" => "ok",
        "Delete" => "bad",
        "Delta" => "info",
        _ => "brand"
    };

    public static string SyncResult(string result) => result switch
    {
        "Success" => "نجحت",
        "AlreadyProcessed" => "سبق تنفيذها",
        "Conflict" => "تعارض",
        "Failed" => "فشلت",
        "Processing" => "قيد التنفيذ",
        "Problems" => "المشاكل فقط",
        _ => result
    };

    public static string SyncResultTone(string result) => result switch
    {
        "Success" => "ok",
        "AlreadyProcessed" => "info",
        "Conflict" => "warn",
        "Failed" => "bad",
        _ => ""
    };

    public static string ConflictStatus(string status) => status switch
    {
        "Pending" => "معلّق",
        "Resolved" => "تم الحل",
        "Rejected" => "مرفوض",
        _ => status
    };

    public static string ConflictStatusTone(string status) => status switch
    {
        "Pending" => "warn",
        "Resolved" => "ok",
        "Rejected" => "bad",
        _ => ""
    };

    public static string Resolution(string? resolution) => resolution switch
    {
        "UseClient" => "اعتُمدت نسخة الجهاز",
        "KeepServer" => "بقيت نسخة السيرفر",
        "Reject" => "رُفضت نسخة الجهاز",
        null or "" => "—",
        _ => resolution
    };

    public static string PaymentMethod(string? method) => method switch
    {
        null or "" => "غير محدد",
        "Cash" => "نقدي",
        "Card" => "بطاقة",
        "Credit" => "آجل",
        "Wallet" or "EWallet" => "محفظة",
        _ => method
    };

    public static string MovementType(string type) => type switch
    {
        "Sale" => "بيع",
        "Purchase" => "شراء",
        "Opening" => "رصيد افتتاحي",
        "Adjustment" => "تسوية",
        "Return" => "مرتجع",
        "Transfer" => "تحويل",
        "Count" => "جرد",
        _ => type
    };

    /// <summary>The explanation for a reason the server gives why the legacy hash cannot be switched off yet.</summary>
    public static string LegacyBlocker(string code) => code switch
    {
        "users_without_syncKey" => "فيه مستخدمين لسه ما سجّلوش مفتاح المزامنة",
        "recent_legacy_sign_in" => "فيه دخول بالهاش القديم خلال آخر ١٤ يوم",
        "no_sign_ins" => "ما فيش أي دخول مسجل في الفترة",
        _ => code
    };

    /// <summary>How recently a copy was used, for the colour of its dot: live | day | week | old | never.</summary>
    public static string Freshness(DateTime? lastActivityUtc, bool isOnline)
    {
        if (isOnline) return "live";
        if (lastActivityUtc is not { } t) return "never";

        var utc = t.Kind == DateTimeKind.Local ? t.ToUniversalTime() : DateTime.SpecifyKind(t, DateTimeKind.Utc);
        var age = DateTime.UtcNow - utc;
        if (age.TotalHours <= 24) return "day";
        if (age.TotalDays <= 7) return "week";
        return "old";
    }
}
