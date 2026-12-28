package c.h;
import android.app.Activity;import android.os.Bundle;import android.webkit.*;import java.io.*;import java.net.*;import java.util.*;
public class M extends Activity{
static StringBuffer log=new StringBuffer();static boolean up;
public void onCreate(Bundle b){super.onCreate(b);serve();WebView w=new WebView(this);WebSettings s=w.getSettings();s.setJavaScriptEnabled(true);s.setDomStorageEnabled(true);s.setAllowUniversalAccessFromFileURLs(true);w.setWebChromeClient(new WebChromeClient());setContentView(w);w.loadUrl("file:///android_asset/i.html");}
static String ip(){try{for(NetworkInterface n:Collections.list(NetworkInterface.getNetworkInterfaces()))for(InetAddress a:Collections.list(n.getInetAddresses()))if(a instanceof Inet4Address&&a.isSiteLocalAddress())return a.getHostAddress();}catch(Exception e){}return "?";}
static synchronized void serve(){if(up)return;up=true;new Thread(){public void run(){try{ServerSocket ss=new ServerSocket(8765);while(true){try{Socket c=ss.accept();c.setSoTimeout(1000);String l=new BufferedReader(new InputStreamReader(c.getInputStream())).readLine();String p=l.split(" ")[1],r="";
if(p.startsWith("/add?m=")){if(log.length()<60000)log.append(p.substring(7)).append(';');}else if(p.equals("/reset"))log.setLength(0);else if(p.equals("/ip"))r=ip();else r=log.toString();
c.getOutputStream().write(("HTTP/1.1 200 OK\r\nAccess-Control-Allow-Origin: *\r\nAccess-Control-Allow-Private-Network: true\r\nContent-Length: "+r.length()+"\r\nConnection: close\r\n\r\n"+r).getBytes());c.close();}catch(Exception e){}}}catch(Exception e){up=false;}}}.start();}}
