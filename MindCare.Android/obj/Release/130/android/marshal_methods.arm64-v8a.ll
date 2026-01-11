; ModuleID = 'obj\Release\130\android\marshal_methods.arm64-v8a.ll'
source_filename = "obj\Release\130\android\marshal_methods.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android"


%struct.MonoImage = type opaque

%struct.MonoClass = type opaque

%struct.MarshalMethodsManagedClass = type {
	i32,; uint32_t token
	%struct.MonoClass*; MonoClass* klass
}

%struct.MarshalMethodName = type {
	i64,; uint64_t id
	i8*; char* name
}

%class._JNIEnv = type opaque

%class._jobject = type {
	i8; uint8_t b
}

%class._jclass = type {
	i8; uint8_t b
}

%class._jstring = type {
	i8; uint8_t b
}

%class._jthrowable = type {
	i8; uint8_t b
}

%class._jarray = type {
	i8; uint8_t b
}

%class._jobjectArray = type {
	i8; uint8_t b
}

%class._jbooleanArray = type {
	i8; uint8_t b
}

%class._jbyteArray = type {
	i8; uint8_t b
}

%class._jcharArray = type {
	i8; uint8_t b
}

%class._jshortArray = type {
	i8; uint8_t b
}

%class._jintArray = type {
	i8; uint8_t b
}

%class._jlongArray = type {
	i8; uint8_t b
}

%class._jfloatArray = type {
	i8; uint8_t b
}

%class._jdoubleArray = type {
	i8; uint8_t b
}

; assembly_image_cache
@assembly_image_cache = local_unnamed_addr global [0 x %struct.MonoImage*] zeroinitializer, align 8
; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = local_unnamed_addr constant [134 x i64] [
	i64 120698629574877762, ; 0: Mono.Android => 0x1accec39cafe242 => 12
	i64 181099460066822533, ; 1: Microcharts.Droid.dll => 0x28364ffda4c4985 => 9
	i64 197751585713159992, ; 2: ICSharpCode.SharpZipLib.dll => 0x2be8e04fc33ff38 => 6
	i64 232391251801502327, ; 3: Xamarin.AndroidX.SavedState.dll => 0x3399e9cbc897277 => 52
	i64 702024105029695270, ; 4: System.Drawing.Common => 0x9be17343c0e7726 => 2
	i64 710500338161506772, ; 5: SixLabors.Fonts.dll => 0x9dc344b0ce959d4 => 18
	i64 720058930071658100, ; 6: Xamarin.AndroidX.Legacy.Support.Core.UI => 0x9fe29c82844de74 => 46
	i64 870603111519317375, ; 7: SQLitePCLRaw.lib.e_sqlite3.android => 0xc1500ead2756d7f => 26
	i64 872800313462103108, ; 8: Xamarin.AndroidX.DrawerLayout => 0xc1ccf42c3c21c44 => 44
	i64 887546508555532406, ; 9: Microcharts.Forms => 0xc5132d8dc173876 => 10
	i64 996343623809489702, ; 10: Xamarin.Forms.Platform => 0xdd3b93f3b63db26 => 60
	i64 1000557547492888992, ; 11: Mono.Security.dll => 0xde2b1c9cba651a0 => 66
	i64 1120440138749646132, ; 12: Xamarin.Google.Android.Material.dll => 0xf8c9a5eae431534 => 62
	i64 1301485588176585670, ; 13: SQLitePCLRaw.core => 0x120fce3f338e43c6 => 25
	i64 1416135423712704079, ; 14: Microcharts => 0x13a71faa343e364f => 8
	i64 1425944114962822056, ; 15: System.Runtime.Serialization.dll => 0x13c9f89e19eaf3a8 => 4
	i64 1507091876539346714, ; 16: Plugin.SimpleAudioPlayer.Abstractions => 0x14ea4413a9012f1a => 16
	i64 1518315023656898250, ; 17: SQLitePCLRaw.provider.e_sqlite3 => 0x151223783a354eca => 27
	i64 1624659445732251991, ; 18: Xamarin.AndroidX.AppCompat.AppCompatResources.dll => 0x168bf32877da9957 => 37
	i64 1731380447121279447, ; 19: Newtonsoft.Json => 0x18071957e9b889d7 => 14
	i64 1795316252682057001, ; 20: Xamarin.AndroidX.AppCompat.dll => 0x18ea3e9eac997529 => 38
	i64 1836611346387731153, ; 21: Xamarin.AndroidX.SavedState => 0x197cf449ebe482d1 => 52
	i64 1981742497975770890, ; 22: Xamarin.AndroidX.Lifecycle.ViewModel.dll => 0x1b80904d5c241f0a => 49
	i64 1986553961460820075, ; 23: Xamarin.CommunityToolkit => 0x1b91a84d8004686b => 56
	i64 2133195048986300728, ; 24: Newtonsoft.Json.dll => 0x1d9aa1984b735138 => 14
	i64 2165725771938924357, ; 25: Xamarin.AndroidX.Browser => 0x1e0e341d75540745 => 39
	i64 2262844636196693701, ; 26: Xamarin.AndroidX.DrawerLayout.dll => 0x1f673d352266e6c5 => 44
	i64 2329709569556905518, ; 27: Xamarin.AndroidX.Lifecycle.LiveData.Core.dll => 0x2054ca829b447e2e => 48
	i64 2337758774805907496, ; 28: System.Runtime.CompilerServices.Unsafe => 0x207163383edbc828 => 33
	i64 2470498323731680442, ; 29: Xamarin.AndroidX.CoordinatorLayout => 0x2248f922dc398cba => 41
	i64 2547086958574651984, ; 30: Xamarin.AndroidX.Activity.dll => 0x2359121801df4a50 => 36
	i64 2562864436955243915, ; 31: MindCare.Android => 0x23911fa07432e58b => 1
	i64 2592350477072141967, ; 32: System.Xml.dll => 0x23f9e10627330e8f => 34
	i64 2624866290265602282, ; 33: mscorlib.dll => 0x246d65fbde2db8ea => 13
	i64 2783046991838674048, ; 34: System.Runtime.CompilerServices.Unsafe.dll => 0x269f5e7e6dc37c80 => 33
	i64 2960931600190307745, ; 35: Xamarin.Forms.Core => 0x2917579a49927da1 => 58
	i64 3017704767998173186, ; 36: Xamarin.Google.Android.Material => 0x29e10a7f7d88a002 => 62
	i64 3122911337338800527, ; 37: Microcharts.dll => 0x2b56cf50bf1e898f => 8
	i64 3289520064315143713, ; 38: Xamarin.AndroidX.Lifecycle.Common => 0x2da6b911e3063621 => 47
	i64 3522470458906976663, ; 39: Xamarin.AndroidX.SwipeRefreshLayout => 0x30e2543832f52197 => 53
	i64 3531994851595924923, ; 40: System.Numerics => 0x31042a9aade235bb => 32
	i64 3727469159507183293, ; 41: Xamarin.AndroidX.RecyclerView => 0x33baa1739ba646bd => 51
	i64 4337444564132831293, ; 42: SQLitePCLRaw.batteries_v2.dll => 0x3c31b2d9ae16203d => 24
	i64 4525561845656915374, ; 43: System.ServiceModel.Internals => 0x3ece06856b710dae => 65
	i64 4636684751163556186, ; 44: Xamarin.AndroidX.VersionedParcelable.dll => 0x4058d0370893015a => 54
	i64 4794310189461587505, ; 45: Xamarin.AndroidX.Activity => 0x4288cfb749e4c631 => 36
	i64 4795410492532947900, ; 46: Xamarin.AndroidX.SwipeRefreshLayout.dll => 0x428cb86f8f9b7bbc => 53
	i64 5142919913060024034, ; 47: Xamarin.Forms.Platform.Android.dll => 0x475f52699e39bee2 => 59
	i64 5203618020066742981, ; 48: Xamarin.Essentials => 0x4836f704f0e652c5 => 57
	i64 5507995362134886206, ; 49: System.Core.dll => 0x4c705499688c873e => 29
	i64 5624375662354994915, ; 50: SixLabors.ImageSharp.dll => 0x4e0dcbdd9e0596e3 => 19
	i64 6085203216496545422, ; 51: Xamarin.Forms.Platform.dll => 0x5472fc15a9574e8e => 60
	i64 6086316965293125504, ; 52: FormsViewGroup.dll => 0x5476f10882baef80 => 5
	i64 6183170893902868313, ; 53: SQLitePCLRaw.batteries_v2 => 0x55cf092b0c9d6f59 => 24
	i64 6292925294845724920, ; 54: MindCare => 0x5754f636dd5988f8 => 11
	i64 6401687960814735282, ; 55: Xamarin.AndroidX.Lifecycle.LiveData.Core => 0x58d75d486341cfb2 => 48
	i64 6504860066809920875, ; 56: Xamarin.AndroidX.Browser.dll => 0x5a45e7c43bd43d6b => 39
	i64 6548213210057960872, ; 57: Xamarin.AndroidX.CustomView.dll => 0x5adfed387b066da8 => 43
	i64 6659513131007730089, ; 58: Xamarin.AndroidX.Legacy.Support.Core.UI.dll => 0x5c6b57e8b6c3e1a9 => 46
	i64 6671798237668743565, ; 59: SkiaSharp => 0x5c96fd260152998d => 20
	i64 6876862101832370452, ; 60: System.Xml.Linq => 0x5f6f85a57d108914 => 35
	i64 7488575175965059935, ; 61: System.Xml.Linq.dll => 0x67ecc3724534ab5f => 35
	i64 7635363394907363464, ; 62: Xamarin.Forms.Core.dll => 0x69f6428dc4795888 => 58
	i64 7637365915383206639, ; 63: Xamarin.Essentials.dll => 0x69fd5fd5e61792ef => 57
	i64 7654504624184590948, ; 64: System.Net.Http => 0x6a3a4366801b8264 => 3
	i64 7820441508502274321, ; 65: System.Data => 0x6c87ca1e14ff8111 => 64
	i64 7836164640616011524, ; 66: Xamarin.AndroidX.AppCompat.AppCompatResources => 0x6cbfa6390d64d704 => 37
	i64 7927939710195668715, ; 67: SkiaSharp.Views.Android.dll => 0x6e05b32992ed16eb => 21
	i64 8083354569033831015, ; 68: Xamarin.AndroidX.Lifecycle.Common.dll => 0x702dd82730cad267 => 47
	i64 8167236081217502503, ; 69: Java.Interop.dll => 0x7157d9f1a9b8fd27 => 7
	i64 8187102936927221770, ; 70: SkiaSharp.Views.Forms => 0x719e6ebe771ab80a => 22
	i64 8304495330138038410, ; 71: PdfSharpCore.resources.dll => 0x733f7e80efc4a08a => 0
	i64 8329843434826495442, ; 72: ICSharpCode.SharpZipLib => 0x73998c787773f5d2 => 6
	i64 8537064613166331693, ; 73: Plugin.SimpleAudioPlayer.dll => 0x7679bf08cc56372d => 17
	i64 8626175481042262068, ; 74: Java.Interop => 0x77b654e585b55834 => 7
	i64 8649481918441731987, ; 75: PdfSharpCore => 0x780921fa57e23793 => 15
	i64 9324707631942237306, ; 76: Xamarin.AndroidX.AppCompat => 0x8168042fd44a7c7a => 38
	i64 9342122023452561803, ; 77: SixLabors.ImageSharp => 0x81a5e27bd03e518b => 19
	i64 9662334977499516867, ; 78: System.Numerics.dll => 0x8617827802b0cfc3 => 32
	i64 9678050649315576968, ; 79: Xamarin.AndroidX.CoordinatorLayout.dll => 0x864f57c9feb18c88 => 41
	i64 9808709177481450983, ; 80: Mono.Android.dll => 0x881f890734e555e7 => 12
	i64 9988724088721218308, ; 81: MindCare.dll => 0x8a9f13a2db9d9b04 => 11
	i64 9998632235833408227, ; 82: Mono.Security => 0x8ac2470b209ebae3 => 66
	i64 10038780035334861115, ; 83: System.Net.Http.dll => 0x8b50e941206af13b => 3
	i64 10229024438826829339, ; 84: Xamarin.AndroidX.CustomView => 0x8df4cb880b10061b => 43
	i64 10303118382221642606, ; 85: Plugin.SimpleAudioPlayer.Abstractions.dll => 0x8efc0794931e4b6e => 16
	i64 10430153318873392755, ; 86: Xamarin.AndroidX.Core => 0x90bf592ea44f6673 => 42
	i64 11023048688141570732, ; 87: System.Core => 0x98f9bc61168392ac => 29
	i64 11037814507248023548, ; 88: System.Xml => 0x992e31d0412bf7fc => 34
	i64 11122995063473561350, ; 89: Xamarin.CommunityToolkit.dll => 0x9a5cd113fcc3df06 => 56
	i64 11162124722117608902, ; 90: Xamarin.AndroidX.ViewPager => 0x9ae7d54b986d05c6 => 55
	i64 11529969570048099689, ; 91: Xamarin.AndroidX.ViewPager.dll => 0xa002ae3c4dc7c569 => 55
	i64 11739066727115742305, ; 92: SQLite-net.dll => 0xa2e98afdf8575c61 => 23
	i64 11806260347154423189, ; 93: SQLite-net => 0xa3d8433bc5eb5d95 => 23
	i64 12102847907131387746, ; 94: System.Buffers => 0xa7f5f40c43256f62 => 28
	i64 12279246230491828964, ; 95: SQLitePCLRaw.provider.e_sqlite3.dll => 0xaa68a5636e0512e4 => 27
	i64 12451044538927396471, ; 96: Xamarin.AndroidX.Fragment.dll => 0xaccaff0a2955b677 => 45
	i64 12466513435562512481, ; 97: Xamarin.AndroidX.Loader.dll => 0xad01f3eb52569061 => 50
	i64 12538491095302438457, ; 98: Xamarin.AndroidX.CardView.dll => 0xae01ab382ae67e39 => 40
	i64 12550732019250633519, ; 99: System.IO.Compression => 0xae2d28465e8e1b2f => 31
	i64 12963446364377008305, ; 100: System.Drawing.Common.dll => 0xb3e769c8fd8548b1 => 2
	i64 13109727801987935684, ; 101: SixLabors.Fonts => 0xb5ef1bfa438dadc4 => 18
	i64 13370592475155966277, ; 102: System.Runtime.Serialization => 0xb98de304062ea945 => 4
	i64 13403416310143541304, ; 103: Microcharts.Droid => 0xba02801ea6c86038 => 9
	i64 13454009404024712428, ; 104: Xamarin.Google.Guava.ListenableFuture => 0xbab63e4543a86cec => 63
	i64 13492263892638604996, ; 105: SkiaSharp.Views.Forms.dll => 0xbb3e2686788d9ec4 => 22
	i64 13572454107664307259, ; 106: Xamarin.AndroidX.RecyclerView.dll => 0xbc5b0b19d99f543b => 51
	i64 13647894001087880694, ; 107: System.Data.dll => 0xbd670f48cb071df6 => 64
	i64 13959074834287824816, ; 108: Xamarin.AndroidX.Fragment => 0xc1b8989a7ad20fb0 => 45
	i64 13967638549803255703, ; 109: Xamarin.Forms.Platform.Android => 0xc1d70541e0134797 => 59
	i64 14124974489674258913, ; 110: Xamarin.AndroidX.CardView => 0xc405fd76067d19e1 => 40
	i64 14693486184709846151, ; 111: Plugin.SimpleAudioPlayer => 0xcbe9bfd5e7bd7487 => 17
	i64 14792063746108907174, ; 112: Xamarin.Google.Guava.ListenableFuture.dll => 0xcd47f79af9c15ea6 => 63
	i64 14987728460634540364, ; 113: System.IO.Compression.dll => 0xcfff1ba06622494c => 31
	i64 15203992829448345623, ; 114: PdfSharpCore.dll => 0xd2ff6eec96dad817 => 15
	i64 15370334346939861994, ; 115: Xamarin.AndroidX.Core.dll => 0xd54e65a72c560bea => 42
	i64 15509620385401151282, ; 116: MindCare.Android.dll => 0xd73d3d9128fe1f32 => 1
	i64 15609085926864131306, ; 117: System.dll => 0xd89e9cf3334914ea => 30
	i64 15810740023422282496, ; 118: Xamarin.Forms.Xaml => 0xdb6b08484c22eb00 => 61
	i64 16154507427712707110, ; 119: System => 0xe03056ea4e39aa26 => 30
	i64 16324796876805858114, ; 120: SkiaSharp.dll => 0xe28d5444586b6342 => 20
	i64 16517758215407172360, ; 121: PdfSharpCore.resources => 0xe53add9503227b08 => 0
	i64 16755018182064898362, ; 122: SQLitePCLRaw.core.dll => 0xe885c843c330813a => 25
	i64 16833383113903931215, ; 123: mscorlib => 0xe99c30c1484d7f4f => 13
	i64 17001062948826229159, ; 124: Microcharts.Forms.dll => 0xebefe8ad2cd7a9a7 => 10
	i64 17671790519499593115, ; 125: SkiaSharp.Views.Android => 0xf53ecfd92be3959b => 21
	i64 17704177640604968747, ; 126: Xamarin.AndroidX.Loader => 0xf5b1dfc36cac272b => 50
	i64 17710060891934109755, ; 127: Xamarin.AndroidX.Lifecycle.ViewModel => 0xf5c6c68c9e45303b => 49
	i64 17838668724098252521, ; 128: System.Buffers.dll => 0xf78faeb0f5bf3ee9 => 28
	i64 17882897186074144999, ; 129: FormsViewGroup => 0xf82cd03e3ac830e7 => 5
	i64 17892495832318972303, ; 130: Xamarin.Forms.Xaml.dll => 0xf84eea293687918f => 61
	i64 18129453464017766560, ; 131: System.ServiceModel.Internals.dll => 0xfb98c1df1ec108a0 => 65
	i64 18370042311372477656, ; 132: SQLitePCLRaw.lib.e_sqlite3.android.dll => 0xfeef80274e4094d8 => 26
	i64 18380184030268848184 ; 133: Xamarin.AndroidX.VersionedParcelable => 0xff1387fe3e7b7838 => 54
], align 8
@assembly_image_cache_indices = local_unnamed_addr constant [134 x i32] [
	i32 12, i32 9, i32 6, i32 52, i32 2, i32 18, i32 46, i32 26, ; 0..7
	i32 44, i32 10, i32 60, i32 66, i32 62, i32 25, i32 8, i32 4, ; 8..15
	i32 16, i32 27, i32 37, i32 14, i32 38, i32 52, i32 49, i32 56, ; 16..23
	i32 14, i32 39, i32 44, i32 48, i32 33, i32 41, i32 36, i32 1, ; 24..31
	i32 34, i32 13, i32 33, i32 58, i32 62, i32 8, i32 47, i32 53, ; 32..39
	i32 32, i32 51, i32 24, i32 65, i32 54, i32 36, i32 53, i32 59, ; 40..47
	i32 57, i32 29, i32 19, i32 60, i32 5, i32 24, i32 11, i32 48, ; 48..55
	i32 39, i32 43, i32 46, i32 20, i32 35, i32 35, i32 58, i32 57, ; 56..63
	i32 3, i32 64, i32 37, i32 21, i32 47, i32 7, i32 22, i32 0, ; 64..71
	i32 6, i32 17, i32 7, i32 15, i32 38, i32 19, i32 32, i32 41, ; 72..79
	i32 12, i32 11, i32 66, i32 3, i32 43, i32 16, i32 42, i32 29, ; 80..87
	i32 34, i32 56, i32 55, i32 55, i32 23, i32 23, i32 28, i32 27, ; 88..95
	i32 45, i32 50, i32 40, i32 31, i32 2, i32 18, i32 4, i32 9, ; 96..103
	i32 63, i32 22, i32 51, i32 64, i32 45, i32 59, i32 40, i32 17, ; 104..111
	i32 63, i32 31, i32 15, i32 42, i32 1, i32 30, i32 61, i32 30, ; 112..119
	i32 20, i32 0, i32 25, i32 13, i32 10, i32 21, i32 50, i32 49, ; 120..127
	i32 28, i32 5, i32 61, i32 65, i32 26, i32 54 ; 128..133
], align 4

@marshal_methods_number_of_classes = local_unnamed_addr constant i32 0, align 4

; marshal_methods_class_cache
@marshal_methods_class_cache = global [0 x %struct.MarshalMethodsManagedClass] [
], align 8; end of 'marshal_methods_class_cache' array


@get_function_pointer = internal unnamed_addr global void (i32, i32, i32, i8**)* null, align 8

; Function attributes: "frame-pointer"="non-leaf" "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+neon,+outline-atomics" uwtable willreturn writeonly
define void @xamarin_app_init (void (i32, i32, i32, i8**)* %fn) local_unnamed_addr #0
{
	store void (i32, i32, i32, i8**)* %fn, void (i32, i32, i32, i8**)** @get_function_pointer, align 8
	ret void
}

; Names of classes in which marshal methods reside
@mm_class_names = local_unnamed_addr constant [0 x i8*] zeroinitializer, align 8
@__MarshalMethodName_name.0 = internal constant [1 x i8] c"\00", align 1

; mm_method_names
@mm_method_names = local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	; 0
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		i8* getelementptr inbounds ([1 x i8], [1 x i8]* @__MarshalMethodName_name.0, i32 0, i32 0); name
	}
], align 8; end of 'mm_method_names' array


attributes #0 = { "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable willreturn writeonly "frame-pointer"="non-leaf" "target-cpu"="generic" "target-features"="+neon,+outline-atomics" }
attributes #1 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable "frame-pointer"="non-leaf" "target-cpu"="generic" "target-features"="+neon,+outline-atomics" }
attributes #2 = { nounwind }

!llvm.module.flags = !{!0, !1, !2, !3, !4, !5}
!llvm.ident = !{!6}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!2 = !{i32 1, !"branch-target-enforcement", i32 0}
!3 = !{i32 1, !"sign-return-address", i32 0}
!4 = !{i32 1, !"sign-return-address-all", i32 0}
!5 = !{i32 1, !"sign-return-address-with-bkey", i32 0}
!6 = !{!"Xamarin.Android remotes/origin/d17-5 @ 45b0e144f73b2c8747d8b5ec8cbd3b55beca67f0"}
!llvm.linker.options = !{}
