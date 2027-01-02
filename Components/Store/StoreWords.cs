using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace SeeCash.Components.Store;

/// <summary>What the owner's pages say from their script (store-panel.js): the answers of the server by their code, and small labels.</summary>
public static class StoreWords
{
    private static readonly (string Key, string Ar, string En)[] All =
    [
        // the sign-in
        ("invalid_code", "الكود غلط.", "The code is not correct."),
        ("code_expired", "الكود انتهى. اطلب كود جديد.", "The code has expired. Ask for a new one."),
        ("too_many_attempts", "محاولات كتير غلط. اطلب كود جديد.", "Too many wrong tries. Ask for a new code."),
        ("otp_throttled", "استنى شوية قبل ما تطلب كود تاني.", "Wait a moment before asking for another code."),
        ("otp_required", "الدخول انتهى. ابدأ من الأول.", "The sign-in has expired. Start again."),
        ("no_account", "مفيش حساب شغال بالإيميل ده.", "No active account has this e-mail."),

        // no website yet: the shop asks, SeeCash accepts
        ("site_not_asked", "اطلب موقع لمحلك", "Ask for your shop's website"),
        ("site_not_asked_text", "موقع باسم محلك فيه منتجاتك وأسعارها. ابعت الطلب، وأول ما نوافق عليه هتتحكم في الموقع من هنا.", "A website with your shop's name, products and prices. Send the request, and once we accept it you control the website from here."),
        ("site_asked", "طلبك وصل", "We have your request"),
        ("site_asked_text", "بنراجعه دلوقتي. لما نوافق هيجيلك إيميل، وهتلاقي لوحة موقعك هنا.", "We are looking at it. You will get an e-mail once it is accepted, and your website's panel will be here."),
        ("site_refused", "الطلب ماتقبلش", "The request was not accepted"),
        ("site_refused_text", "كلّم سيكاش لو عايز تعرف السبب، أو ابعت الطلب تاني.", "Contact SeeCash to know why, or send the request again."),
        ("site_stopped", "موقعك متوقف", "Your website is stopped"),
        ("site_stopped_text", "الزباين مش شايفينه دلوقتي، ومنتجاتك وإعداداتك محفوظة. كلّم سيكاش عشان يرجع.", "Customers cannot see it now. Your products and settings are kept. Contact SeeCash to bring it back."),

        // what the server refuses
        ("bad_address", "اللينك لازم يبقى حروف إنجليزي صغيرة وأرقام، من 3 لـ 40.", "The address must be 3 to 40 small English letters or digits."),
        ("address_taken", "اللينك ده محجوز. اختار اسم تاني.", "This address is taken. Choose another one."),
        ("name_required", "اكتب الاسم.", "Type the name."),
        ("bad_whatsapp", "رقم الواتساب مش مظبوط.", "The WhatsApp number is not valid."),
        ("whatsapp_required", "عشان الموقع يستقبل طلبات، اكتب رقم الواتساب أو اقفل الطلبات.", "To take orders, type a WhatsApp number or turn orders off."),
        ("bad_pin", "الرقم السري للجملة من 4 لـ 12 رقم.", "The wholesale PIN is 4 to 12 digits."),
        ("same_levels", "سعر القطاعي وسعر الجملة لازم يبقوا مختلفين.", "Retail and wholesale must be different price levels."),
        ("bad_price", "راجع السعر.", "Check the price."),
        ("same_units", "فيه وحدتين بنفس الاسم.", "Two units have the same name."),
        ("too_many_products", "وصلت لأقصى عدد من منتجات الموقع.", "You have reached the most products a website can have of its own."),
        ("bad_percent", "اكتب نسبة من -90 لـ 500، واختار القطاعي أو الجملة.", "Type a percentage from -90 to 500 and choose retail or wholesale."),
        ("bad_picture", "الصورة دي مش نافعة. جرّب صورة تانية.", "This picture cannot be used. Try another one."),
        ("not_saved", "الصورة ماتحفظتش. جرّب تاني.", "The picture was not saved. Try again."),
        ("not_found", "المنتج ده مش موجود. حدّث الصفحة.", "This product is gone. Refresh the page."),
        ("unavailable", "الخدمة مش متاحة دلوقتي. جرّب بعد شوية.", "The service is not available right now. Try again soon."),
        ("busy", "الموقع بيتحدّث دلوقتي. جرّب تاني بعد ثواني.", "The website is being updated. Try again in a few seconds."),
        ("failed", "حصلت مشكلة. جرّب تاني.", "Something went wrong. Try again."),

        // labels
        ("saved", "اتحفظ.", "Saved."),
        ("copied", "اللينك اتنسخ.", "Link copied."),
        ("open", "الموقع مفتوح للزباين", "The website is open"),
        ("closed", "الموقع مقفول", "The website is closed"),
        ("paused", "اشتراك المتجر خلص، والزباين مش شايفين الموقع. كلّم سيكاش للتجديد.", "The store's subscription has ended and customers cannot see the website. Contact SeeCash to renew."),
        ("openIt", "افتح الموقع", "Open the website"),
        ("closeIt", "اقفل الموقع", "Close the website"),
        ("all", "كل التصنيفات", "All categories"),
        ("noCategory", "من غير تصنيف", "No category"),
        ("auto", "تلقائي", "Automatic"),
        ("special", "سعر خاص", "Special price"),
        ("own", "منتج للموقع بس", "Website only"),
        ("out", "غير متوفر", "Not available"),

        // the orders
        ("order", "طلب رقم {0}", "Order {0}"),
        ("orderNew", "جديد", "New"),
        ("orderTaken", "بيتجهز على {0}", "Being prepared at {0}"),
        ("orderDone", "اتسلّم", "Done"),
        ("orderSold", "فاتورة رقم {0}", "Invoice {0}"),
        ("orderRefused", "مرفوض", "Refused"),
        ("orderDelivery", "توصيل", "Delivery"),
        ("orderPickup", "هيستلم من المحل", "Will collect it"),
        ("orderTotal", "الإجمالي", "Total"),
        ("orderAsk", "السعر من المحل", "price from the shop"),
        ("orderSeen", "الزبون شاف {0}", "the customer saw {0}"),
        ("orderFinish", "اتسلّم", "Done"),
        ("orderRefuse", "ارفض", "Refuse"),
        ("orderReopen", "رجّعه مستني", "Waiting again"),
        ("orderWhatsApp", "واتساب", "WhatsApp"),
        ("askFinish", "تقفل طلب رقم {0}؟ ده مش بيعمل فاتورة ولا بيخصم مخزون.", "Close order {0}? This makes no invoice and changes no stock."),
        ("askRefuse", "ليه الطلب اترفض؟ (اختياري، وليك إنت بس)", "Why is it refused? (optional, only for you)"),
        ("noOrders", "مفيش طلبات مستنية.", "No orders are waiting."),
        ("noDone", "لسه مفيش طلبات خلصت.", "No finished orders yet."),
        ("newOrder", "فيه طلب جديد", "There is a new order"),
        ("order_changed", "الطلب اتغير من مكان تاني. دي حالته دلوقتي.", "The order was changed somewhere else. This is how it is now."),
        ("stopped", "موقوف في الكاشير", "Stopped at the cashier"),
        ("stock", "المخزون", "Stock"),
        ("retail", "قطاعي", "Retail"),
        ("wholesale", "جملة", "Wholesale"),
        ("noPrice", "من غير سعر", "No price"),
        ("cashierPrice", "الكاشير", "Cashier"),
        ("empty", "مفيش منتجات هنا.", "No products here."),
        ("emptySite", "الموقع لسه فاضي. هات منتجات الكاشير أو ضيف منتج.", "The website is empty. Bring the cashier's products or add one."),
        ("page", "صفحة {0} من {1}", "Page {0} of {1}"),
        ("selected", "{0} متعلّم عليهم", "{0} selected"),
        ("changed", "اتغيّر {0}.", "{0} changed."),
        ("importAll", "هات كل منتجات الكاشير ({0})", "Bring all the cashier's products ({0})"),
        ("newProduct", "منتج جديد للموقع", "New website product"),
        ("editProduct", "تعديل المنتج", "Edit the product"),
        ("askRemove", "تشيل {0} من الموقع؟ هيفضلوا في الكاشير زي ما هم، وتقدر ترجّعهم.", "Take {0} off the website? They stay in the cashier, and you can bring them back."),
        ("askRemoveAll", "تشيل كل المنتجات دي من الموقع ({0})؟ هتفضل في الكاشير زي ما هي، وتقدر ترجّعها.", "Take all of these off the website ({0})? They stay in the cashier, and you can bring them back."),
        ("askLink", "اللينك القديم للجملة هيقف عند كل اللي معاهم. تكمّل؟", "The old wholesale link stops working for everyone who has it. Go on?"),
        ("askPrices", "هتغيّر الأسعار على الموقع بنسبة {0}%. تكمّل؟", "This changes the prices on the website by {0}%. Go on?"),
        ("askReset", "كل الأسعار اللي غيّرتها بإيدك هترجع لسعر الكاشير. تكمّل؟", "Every price you changed by hand goes back to the cashier's. Go on?"),
        ("askSignOut", "هتخرج من كل الأجهزة. تكمّل؟", "You will be signed out on every device. Go on?"),
        ("askSlug", "اللينك القديم هيقف عند الناس اللي معاهم. تكمّل؟", "People who have the old link will not be able to open it. Go on?"),
        ("askLeave", "فيه تعديلات لسه ماتحفظتش.", "Some changes are not saved."),
        ("lastData", "آخر بيانات وصلت من الكاشير: {0}", "Last data from the cashier: {0}"),
        ("usedLevel", "شغال دلوقتي على: {0}", "Now using: {0}"),
        ("add", "ضيف للموقع", "Add to the website"),
        ("remove", "شيل من الموقع", "Take off the website"),
        ("restore", "رجّع للموقع", "Bring back"),
        ("products", "منتج", "products")
    ];

    public static MarkupString Json(bool arabic) => new(JsonSerializer.Serialize(All.ToDictionary(w => w.Key, w => arabic ? w.Ar : w.En)));
}
