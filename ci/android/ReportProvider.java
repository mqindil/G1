package com.mqindil.reports;

import android.app.Activity;
import android.content.*;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.BatteryManager;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;
import java.io.File;
import java.io.FileNotFoundException;
import java.util.Locale;

// Installed in the diagnostic Gradle project only. The provider is private.
// The recipient gets read access to the single archive selected by the tester.
public final class ReportProvider extends ContentProvider {
    @Override public boolean onCreate() { return true; }
    private static File root(Context c) {
        // Unity temporaryCachePath on Android is normally the external cache.
        return new File(c.getCacheDir(),"zar3a-reports");
    }
    public static String battery(Activity a) {
        Intent status=a.registerReceiver(null,new IntentFilter(Intent.ACTION_BATTERY_CHANGED));
        if(status==null || !status.hasExtra(BatteryManager.EXTRA_TEMPERATURE)) return "n/a";
        return String.format(Locale.ROOT,"%.1f C",status.getIntExtra(BatteryManager.EXTRA_TEMPERATURE,0)/10.0);
    }
    public static void share(Activity a,String archive) throws java.io.IOException {
        File source=new File(archive).getCanonicalFile();
        String name=source.getName();
        if(!name.matches("zar3a-[0-9a-f]{32}\\.zip") ||
           !(source.getParentFile().equals(a.getCacheDir().getCanonicalFile()) ||
             (a.getExternalCacheDir()!=null && source.getParentFile().equals(a.getExternalCacheDir().getCanonicalFile()))))
            throw new java.io.IOException("Outside report cache");
        File folder=root(a);
        if(!folder.isDirectory() && !folder.mkdirs()) throw new java.io.IOException("No cache");
        File dest=new File(folder,name);
        try(java.io.FileInputStream in=new java.io.FileInputStream(source);
            java.io.FileOutputStream out=new java.io.FileOutputStream(dest)) {
            byte[] buf=new byte[32768];
            for(int n;(n=in.read(buf))!=-1;) out.write(buf,0,n);
        }
        Uri item=new Uri.Builder().scheme("content").authority(a.getPackageName()+".report").appendPath(name).build();
        Intent send=new Intent(Intent.ACTION_SEND).setType("application/zip")
            .putExtra(Intent.EXTRA_STREAM,item).addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        send.setClipData(ClipData.newRawUri("Zar3a report",item));
        a.runOnUiThread(()->a.startActivity(Intent.createChooser(send,"Share Zar3a report")));
    }
    private File resolve(Uri u) {
        String name=u.getLastPathSegment();
        if(u.getPathSegments().size()!=1 || name==null || !name.matches("zar3a-[0-9a-f]{32}\\.zip"))
            throw new SecurityException("Unknown report");
        return new File(root(getContext()),name);
    }
    @Override public String getType(Uri u) { return "application/zip"; }
    @Override public ParcelFileDescriptor openFile(Uri u,String mode) throws FileNotFoundException {
        if(!"r".equals(mode)) throw new FileNotFoundException("Read only");
        return ParcelFileDescriptor.open(resolve(u),ParcelFileDescriptor.MODE_READ_ONLY);
    }
    @Override public Cursor query(Uri u,String[] columns,String sel,String[] args,String sort) {
        File f=resolve(u);
        String[] names=columns==null?new String[]{OpenableColumns.DISPLAY_NAME,OpenableColumns.SIZE}:columns;
        MatrixCursor cursor=new MatrixCursor(names);
        MatrixCursor.RowBuilder row=cursor.newRow();
        for(String column:names) {
            if(OpenableColumns.DISPLAY_NAME.equals(column)) row.add("Zar3a-report.zip");
            else if(OpenableColumns.SIZE.equals(column)) row.add(f.length());
            else row.add(null);
        }
        return cursor;
    }
    @Override public Uri insert(Uri u,ContentValues v) {throw new UnsupportedOperationException();}
    @Override public int delete(Uri u,String s,String[] args) {throw new UnsupportedOperationException();}
    @Override public int update(Uri u,ContentValues v,String s,String[] args) {throw new UnsupportedOperationException();}
}
