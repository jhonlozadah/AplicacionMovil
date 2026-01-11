package crc6479adb240a676d95e;


public class TextToSpeechService_Android
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		android.speech.tts.TextToSpeech.OnInitListener
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onInit:(I)V:GetOnInit_IHandler:Android.Speech.Tts.TextToSpeech/IOnInitListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n" +
			"";
		mono.android.Runtime.register ("MindCare.Droid.Services.TextToSpeechService_Android, MindCare.Android", TextToSpeechService_Android.class, __md_methods);
	}


	public TextToSpeechService_Android ()
	{
		super ();
		if (getClass () == TextToSpeechService_Android.class) {
			mono.android.TypeManager.Activate ("MindCare.Droid.Services.TextToSpeechService_Android, MindCare.Android", "", this, new java.lang.Object[] {  });
		}
	}


	public void onInit (int p0)
	{
		n_onInit (p0);
	}

	private native void n_onInit (int p0);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
