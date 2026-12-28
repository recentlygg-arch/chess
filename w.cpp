#include <winsock2.h>
#include <windows.h>
#include <shellapi.h>
#include <string>
#include <cstdio>
#include "page.h"
int main(){WSADATA d;WSAStartup(514,&d);SOCKET s=socket(AF_INET,SOCK_STREAM,0);sockaddr_in a={};a.sin_family=AF_INET;a.sin_port=htons(8765);
if(bind(s,(sockaddr*)&a,sizeof a)||listen(s,16)){puts("Port 8765 busy");Sleep(4000);return 1;}
puts("Chess: http://localhost:8765\nDo not close this window while playing.");ShellExecuteA(0,"open","http://localhost:8765",0,0,1);std::string log;
for(;;){SOCKET c=accept(s,0,0);DWORD t=1000;setsockopt(c,SOL_SOCKET,SO_RCVTIMEO,(char*)&t,sizeof t);char q[2048]={};if(recv(c,q,2047,0)>0){std::string l=q,p,r,type="text/plain";size_t x=l.find(' '),y=l.find(' ',x+1);if(y!=std::string::npos)p=l.substr(x+1,y-x-1);
if(p=="/"){r.assign((char*)page,page_len);type="text/html; charset=utf-8";}else if(p.rfind("/add?m=",0)==0){if(log.size()<60000)log+=p.substr(7)+";";}else if(p=="/reset")log="";else if(p=="/ip"){char h[256];gethostname(h,256);hostent*e=gethostbyname(h);if(e)for(int i=0;e->h_addr_list[i];i++){if(i)r+=" / ";r+=inet_ntoa(*(in_addr*)e->h_addr_list[i]);}}else r=log;
std::string o="HTTP/1.1 200 OK\r\nContent-Type: "+type+"\r\nAccess-Control-Allow-Origin: *\r\nAccess-Control-Allow-Private-Network: true\r\nConnection: close\r\nContent-Length: "+std::to_string(r.size())+"\r\n\r\n"+r;send(c,o.data(),o.size(),0);}closesocket(c);}}
