using System.Collections.Generic;
using System.Numerics;
using System.Reflection;

namespace CREDIT.Integration.Core.Global
{
	public static class AppExceptions
	{
		public static IDictionary<int, string[]> ExceptionMessages = new Dictionary<int, string[]>()
		{
			{1,new string[]{ "Record Not Existed", "هذا السجل غير موجود "}  },
			{2,new string[]{ "Model is not valid", "بيانات غير صحيحة "}  },
			{3,new string[]{ "Not Authorized" , " غير مسموح "}  },
			{4,new string[]{ "A property called {0} can't be accessed for type {1}." , " "}  },
			{5,new string[]{ "Username or password incorrect!", "معلومات الدخول غير صحيحة"}  },
			{6,  new string[]{"Cannot delete the user" , "لا يمكن حذف المستخدم "} },
			{7,  new string[]{"Record is already existed!" , "هذا السجل موجود بالفعل"} },
			{8,  new string[]{"Record creation failed! Please check the record details and try again." , "لا يمكن اضافة السجل برجاء مراجعة البيانات و المحاولة فى وقت لاحق"} },
			{9,  new string[]{"Record update failed! Please check the record details and try again." , "لا يمكن تعديل السجل برجاء مراجعة البيانات و المحاولة فى وقت لاحق " } },
			{10, new string[]{ "Record delete failed!" , "لم يتم الحذف بنجاح"} },
			{11, new string[]{ "Record name already existed" , "هذا الاسم موجود بالفعل "} },
			{12, new string[]{ "Record email already existed" , " هذا البريد موجود بالفعل"} },
			{13, new string[]{ "Tenancy name already existed" , "اسم المستأجر موجود بالفعل "} },
			{14, new string[]{ "Tenant expected!" , " "} },
			{15, new string[]{ "Tenant cannot be zero!" , " "} },
			{16, new string[]{ "Attachments Required" , "المرفقات مطلوبة"} },
			{17, new string[]{ "Could Not Move Files" , "لا يمكن نقل الملفات"} },
			{18, new string[]{ "Mapper Issue" , "يوجد مشكله فى "} },
			{19,new string[]{ "InCorrect File Length" , "حجم الملف غير صحيح "}  },
			{20,new string[]{"Phone Number Already Exist" , "رقم الهاتف موجود بالفعل "}  },
			{21,new string[]{"Email Already Exist" , "البريد الالكترونى موجود بالفعل "}  },
			{22,new string[]{"ClientId Already Exist" , "رقم الهوية موجود بالفعل "}  },
			{23,new string[]{"Yakeen Client Not Found" , " لم يتم العثور على بيانات من خدمة يقين"}  },
			{24,new string[]{ "Dakhlee Client Not Found", "لم يتم العثور على بيانات من خدمة دخلى"}  },
			{25,new string[]{ "Otp Not Found" , " كود التفعيل غير صحيح"}  },
			{26,new string[]{ "Otp Not Math" , "كود التفعيل غير متطابق "}  },
			{27,new string[]{"OtpExpired" , " تم انتهاء صلاحية كود التفعيل"}  },
			{28,new string[]{"Send Mail Failed" , "لم يتم ارسال البريد الالكترونى بنجاح "}  },
			{29,new string[]{"Send SMS Failed" , "لم يتم ارسال الرسالة بنجاح "}  },
			{30,new string[]{"Email Expired" , "تم انتهاء صلاحية البريد "}  },
			{31,new string[]{"User Not Found" , " هذا المستخدم غير موجود"}  },
			{32,new string[]{"Email Already Confirmed" , "تم تأكيد البريد الالكترونى بالفعل "}  },
			{33,new string[]{"Password Alreay in Use , please choose another one" , "كلمة المرور مستخدمه من قبل برجاء اختيار كلمة مرور أخرى" }  },
			{34,new string[]{"Key Not Valid" , "بريد التفعيل غير صحيح"}  },
			{35,new string[]{ "Dear, due to failed login attempts your account has been disabled, to reset your password"
				, "عزيزي ، بسبب محاولات تسجيل الدخول الفاشلة ، تم تعطيل حسابك ، لإعادة تعيين كلمة المرور الخاصة بك ،  "}  },

			{36,new string[]{ "User Not Active for 3 months", " هذا المستخدم غير مفعل لمده 3 شهور"}  },
			{37,new string[]{ "User phone is Not confirmed", "لم يتم تأكيد رقم الهاتف"}  },
			{38,new string[]{ "User Email is Not confirmed", "لم يتم تفعيل البريد الالكترونى "}  },
			{39,new string[]{ "User Login Data Not Correct", " بيانات الدخول غير صحيح"}  },
			{40,new string[]{ "Failed To generate user session for User", "لم يتم انشاء جلسة للمستخدم بنجاح "}  },
			{41,new string[]{ "Empty Response", "رد فارغ "}  },
			{42,new string[]{"Sms Settings Not Exist" , "اعدادات الرسالئل غير صحيحة "}  },
			{43,new string[]{"Yakeen Address Not Found" , " لم يتم الحصول على بيانات العنوان من يقين"}  },
			{45,new string[]{ "Password Minimum length 8 charcters and maximum length 12 charcters", "الحد الأدنى لطول كلمة المرور  8 أحرف والحد الأقصى 12 حرفا" } },
			{46,new string[]{ "The password must contain letters and numbers with at least one capital letter.The password must contain at least one symbol (” @! {}&$<>=”)", " (” @! {}&$<>=”) يجب أن تحتوي كلمة المرور على الأقل أحرف كبيرة، صغيرة، أرقام، رموز" }  },
			{47,new string[]{ "The password must contain letters and numbers with at least one capital letter.The password must contain at least one symbol (” @! {}&$<>=”)", " (” @! {}&$<>=”) يجب أن تحتوي كلمة المرور على الأقل أحرف كبيرة، صغيرة، أرقام، رموز" }  },
			{48,new string[]{ "The password must contain letters and numbers with at least one capital letter.The password must contain at least one symbol (” @! {}&$<>=”)", " (” @! {}&$<>=”) يجب أن تحتوي كلمة المرور على الأقل أحرف كبيرة، صغيرة، أرقام، رموز" } },
			{49, new string[] { "please confirm terms and conditions", "برجاء الموافقة علي الشروط والاحكام" } },
			{50 , new string[]{ "OTP After One Minute", "كلمة السر المؤقتة بعد 1 دقيقه" } },
			{51 , new string[]{ "Dear The entered mobile number doesn’t belong to the ID number above.", "عزيزي إن رقم الهاتف المدخل غير مرتبط برقم الهوية اعلاه" } },
			{52 , new string[]{"Your account has been deleted , you can't login now." , "تم حذف الحساب الخاص بيك . لا يمكنك تسجيل الدخول الان"} },
			{53 , new string[]{ "Dear {0} The entered Phone Number is already exist, kindly try with new one.", "عزيزي {0} إن الهاتف المدخل مستخدم مسبقآ، نأمل إدخال هاتف جديد " } },
			{54 , new string[]{ "Dear {0} The entered email is already exist, kindly try with new one.", "عزيزي {0} إن البريد المدخل مستخدم مسبقآ، نأمل إدخال بريد إلكتروني جديد " } },
			{101, new string[]{ "Dear , due to the policies of the finance providers via a CREDIT platform, you have not been able to get any quotations, for further assistance contact us via:", "عزيزي العميل، نظرا لسياسات الجهات التمويلية عبر منصة كردت فإنك لم تتمكن من الحصول على أي عرض تمويلي، لمزيد من المساعدة تواصل معنا عبر" } },
			{107, new string[]{ "Dakhlee Data Not Found", "لم يتم العثور على بيانات من خدمة دخلى"}  },
			{109, new string[]{ "Lean IBAN Verification Failed", "فشل التحقق من رقم الآيبان"}  },
			{110, new string[]{ "HyperPay Payment Not Found", "لم يتم العثور على بيانات الدفع"}  },
			{111, new string[]{ "HyperPay CheckOut ID Not Found", "لم يتم العثور على معرف الدفع"}  },
			{112, new string[]{ "Simah Nationality Mapping Failed", "فشل في تحويل رمز الجنسية إلى رمز سمة"}  },
			{113, new string[]{ "Simah Nationality Code Invalid", "رمز الجنسية غير صحيح"}  },
			{114, new string[]{ "Simah Nationality Code Required", "رمز الجنسية مطلوب للعملاء غير السعوديين"}  }
		 };
	}
}
