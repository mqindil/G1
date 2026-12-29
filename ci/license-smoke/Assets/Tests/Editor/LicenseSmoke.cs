using NUnit.Framework;
using UnityEngine;

public sealed class LicenseSmoke
{
    [Test]
    public void PinnedEditorRunsManagedCode()
    {
        Assert.That(Application.unityVersion, Is.EqualTo("6000.0.58f2"));
        Assert.That(Vector3.Distance(Vector3.zero, Vector3.one), Is.EqualTo(Mathf.Sqrt(3f)).Within(0.0001f));
        Debug.Log("ZAR3A_LICENSE_SMOKE: Unity editor executed managed test code.");
    }
}
