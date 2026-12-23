// Auto-generated DWF logging proxy (see gen_dwf_proxy.py)
#define WIN32 1
#define DWFAPI extern "C"
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "dwf.h"

static HMODULE g_real = NULL;
static void* resolve_real(const char* name) {
    if (!g_real) {
        const char* p = getenv("DWF_REAL_DLL");
        if (!p) p = "dwf_real.dll";
        g_real = LoadLibraryA(p);
        if (!g_real) {
            g_real = LoadLibraryA("C:\\Windows\\SysWOW64\\dwf.dll");
        }
    }
    if (!g_real) return NULL;
    return (void*)GetProcAddress(g_real, name);
}
static void logline(const char* s) {
    const char* p = getenv("DWF_TRACE_LOG");
    if (!p) p = "dwf_trace.log";
    FILE* f = fopen(p, "a");
    if (f) { fputs(s, f); fputc('\n', f); fclose(f); }
}
static void append_str(char* buf, size_t cap, const char* s) {
    size_t n = strlen(buf);
    if (n < cap - 1) strncat(buf, s, cap - 1 - n);
}

typedef int (__cdecl *PFN_Dummy)(void);

extern "C" int __cdecl FDwfAnalogIOChannelCount(HDWF hdwf, int * pnChannel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pnChannel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelCount");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelCount(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnChannel ? " pnChannel=ptr" : " pnChannel=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pnChannel) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelCount => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelInfo(HDWF hdwf, int idxChannel, int * pnNodes) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int * pnNodes);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnNodes ? " pnNodes=ptr" : " pnNodes=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, pnNodes) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelName(HDWF hdwf, int idxChannel, char *szName, char *szLabel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, char *szName, char *szLabel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelName");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelName(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " szName=str");
    append_str(msg, sizeof(msg), " szLabel=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, szName, szLabel) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelName => %d", r);
    { char b[600]; const char* s = szName ? szName : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szName=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    { char b[600]; const char* s = szLabel ? szLabel : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szLabel=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeGet(HDWF hdwf, int idxChannel, int idxNode, double * pvalue) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, double * pvalue);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pvalue ? " pvalue=ptr" : " pvalue=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, pvalue) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeInfo(HDWF hdwf, int idxChannel, int idxNode, ANALOGIO * panalogio) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, ANALOGIO * panalogio);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), panalogio ? " panalogio=ptr" : " panalogio=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, panalogio) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeName(HDWF hdwf, int idxChannel, int idxNode, char *szNodeName, char *szNodeUnits) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, char *szNodeName, char *szNodeUnits);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeName");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeName(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " szNodeName=str");
    append_str(msg, sizeof(msg), " szNodeUnits=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, szNodeName, szNodeUnits) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeName => %d", r);
    { char b[600]; const char* s = szNodeName ? szNodeName : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szNodeName=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    { char b[600]; const char* s = szNodeUnits ? szNodeUnits : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szNodeUnits=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeSet(HDWF hdwf, int idxChannel, int idxNode, double value) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, double value);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " value=%.17g", (double)value); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, value) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeSetInfo(HDWF hdwf, int idxChannel, int idxNode, double * pmin, double * pmax, int * pnSteps) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, double * pmin, double * pmax, int * pnSteps);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeSetInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeSetInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pmin ? " pmin=ptr" : " pmin=null");
    append_str(msg, sizeof(msg), pmax ? " pmax=ptr" : " pmax=null");
    append_str(msg, sizeof(msg), pnSteps ? " pnSteps=ptr" : " pnSteps=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, pmin, pmax, pnSteps) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeSetInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOChannelNodeStatus(HDWF hdwf, int idxChannel, int idxNode, double * pvalue) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxNode, double * pvalue);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOChannelNodeStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOChannelNodeStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxNode=%lld", (long long)idxNode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pvalue ? " pvalue=ptr" : " pvalue=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxNode, pvalue) : 0;
    sprintf(msg, "< FDwfAnalogIOChannelNodeStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOConfigure(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOConfigure");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOConfigure(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfAnalogIOConfigure => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOEnableGet(HDWF hdwf, int * pfMasterEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfMasterEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOEnableGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOEnableGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfMasterEnable ? " pfMasterEnable=ptr" : " pfMasterEnable=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfMasterEnable) : 0;
    sprintf(msg, "< FDwfAnalogIOEnableGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOEnableInfo(HDWF hdwf, int * pfSet, int * pfStatus) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfSet, int * pfStatus);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOEnableInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOEnableInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfSet ? " pfSet=ptr" : " pfSet=null");
    append_str(msg, sizeof(msg), pfStatus ? " pfStatus=ptr" : " pfStatus=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfSet, pfStatus) : 0;
    sprintf(msg, "< FDwfAnalogIOEnableInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOEnableSet(HDWF hdwf, int fMasterEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int fMasterEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOEnableSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOEnableSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fMasterEnable=%lld", (long long)fMasterEnable); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fMasterEnable) : 0;
    sprintf(msg, "< FDwfAnalogIOEnableSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOEnableStatus(HDWF hdwf, int * pfMasterEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfMasterEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOEnableStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOEnableStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfMasterEnable ? " pfMasterEnable=ptr" : " pfMasterEnable=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfMasterEnable) : 0;
    sprintf(msg, "< FDwfAnalogIOEnableStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOReset(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOReset");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOReset(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfAnalogIOReset => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogIOStatus(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogIOStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogIOStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfAnalogIOStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInAcquisitionModeSet(HDWF hdwf, ACQMODE acqmode) {
    typedef int (__cdecl *PFN)(HDWF hdwf, ACQMODE acqmode);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInAcquisitionModeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInAcquisitionModeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " acqmode=%lld", (long long)acqmode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, acqmode) : 0;
    sprintf(msg, "< FDwfAnalogInAcquisitionModeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInBufferSizeGet(HDWF hdwf, int * pnSize) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pnSize);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInBufferSizeGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInBufferSizeGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnSize ? " pnSize=ptr" : " pnSize=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pnSize) : 0;
    sprintf(msg, "< FDwfAnalogInBufferSizeGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInBufferSizeInfo(HDWF hdwf, int * pnSizeMin, int * pnSizeMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pnSizeMin, int * pnSizeMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInBufferSizeInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInBufferSizeInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnSizeMin ? " pnSizeMin=ptr" : " pnSizeMin=null");
    append_str(msg, sizeof(msg), pnSizeMax ? " pnSizeMax=ptr" : " pnSizeMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pnSizeMin, pnSizeMax) : 0;
    sprintf(msg, "< FDwfAnalogInBufferSizeInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInBufferSizeSet(HDWF hdwf, int nSize) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int nSize);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInBufferSizeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInBufferSizeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " nSize=%lld", (long long)nSize); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, nSize) : 0;
    sprintf(msg, "< FDwfAnalogInBufferSizeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInChannelCount(HDWF hdwf, int * pcChannel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcChannel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInChannelCount");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInChannelCount(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcChannel ? " pcChannel=ptr" : " pcChannel=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcChannel) : 0;
    sprintf(msg, "< FDwfAnalogInChannelCount => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInChannelEnableSet(HDWF hdwf, int idxChannel, int fEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int fEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInChannelEnableSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInChannelEnableSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fEnable=%lld", (long long)fEnable); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, fEnable) : 0;
    sprintf(msg, "< FDwfAnalogInChannelEnableSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInChannelOffsetSet(HDWF hdwf, int idxChannel, double voltOffset) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double voltOffset);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInChannelOffsetSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInChannelOffsetSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " voltOffset=%.17g", (double)voltOffset); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, voltOffset) : 0;
    sprintf(msg, "< FDwfAnalogInChannelOffsetSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInChannelRangeSet(HDWF hdwf, int idxChannel, double voltsRange) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double voltsRange);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInChannelRangeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInChannelRangeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " voltsRange=%.17g", (double)voltsRange); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, voltsRange) : 0;
    sprintf(msg, "< FDwfAnalogInChannelRangeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInConfigure(HDWF hdwf, int fReconfigure, int fStart) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int fReconfigure, int fStart);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInConfigure");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInConfigure(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fReconfigure=%lld", (long long)fReconfigure); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fStart=%lld", (long long)fStart); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fReconfigure, fStart) : 0;
    sprintf(msg, "< FDwfAnalogInConfigure => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInFrequencyGet(HDWF hdwf, double * phzFrequency) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double * phzFrequency);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInFrequencyGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInFrequencyGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phzFrequency ? " phzFrequency=ptr" : " phzFrequency=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, phzFrequency) : 0;
    sprintf(msg, "< FDwfAnalogInFrequencyGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInFrequencyInfo(HDWF hdwf, double * phzMin, double * phzMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double * phzMin, double * phzMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInFrequencyInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInFrequencyInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phzMin ? " phzMin=ptr" : " phzMin=null");
    append_str(msg, sizeof(msg), phzMax ? " phzMax=ptr" : " phzMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, phzMin, phzMax) : 0;
    sprintf(msg, "< FDwfAnalogInFrequencyInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInFrequencySet(HDWF hdwf, double hzFrequency) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double hzFrequency);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInFrequencySet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInFrequencySet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " hzFrequency=%.17g", (double)hzFrequency); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, hzFrequency) : 0;
    sprintf(msg, "< FDwfAnalogInFrequencySet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatus(HDWF hdwf, int fReadData, DwfState * psts) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int fReadData, DwfState * psts);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fReadData=%lld", (long long)fReadData); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), psts ? " psts=ptr" : " psts=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fReadData, psts) : 0;
    sprintf(msg, "< FDwfAnalogInStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusAutoTriggered(HDWF hdwf, int * pfAuto) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfAuto);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusAutoTriggered");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusAutoTriggered(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfAuto ? " pfAuto=ptr" : " pfAuto=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfAuto) : 0;
    sprintf(msg, "< FDwfAnalogInStatusAutoTriggered => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusData(HDWF hdwf, int idxChannel, double * rgdVoltData, int cdData) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double * rgdVoltData, int cdData);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusData");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusData(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), rgdVoltData ? " rgdVoltData=ptr" : " rgdVoltData=null");
    { char b[64]; sprintf(b, " cdData=%lld", (long long)cdData); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, rgdVoltData, cdData) : 0;
    sprintf(msg, "< FDwfAnalogInStatusData => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusIndexWrite(HDWF hdwf, int * pidxWrite) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pidxWrite);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusIndexWrite");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusIndexWrite(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pidxWrite ? " pidxWrite=ptr" : " pidxWrite=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pidxWrite) : 0;
    sprintf(msg, "< FDwfAnalogInStatusIndexWrite => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusSample(HDWF hdwf, int idxChannel, double * pdVoltSample) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double * pdVoltSample);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusSample");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusSample(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pdVoltSample ? " pdVoltSample=ptr" : " pdVoltSample=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, pdVoltSample) : 0;
    sprintf(msg, "< FDwfAnalogInStatusSample => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusSamplesLeft(HDWF hdwf, int * pcSamplesLeft) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcSamplesLeft);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusSamplesLeft");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusSamplesLeft(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcSamplesLeft ? " pcSamplesLeft=ptr" : " pcSamplesLeft=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcSamplesLeft) : 0;
    sprintf(msg, "< FDwfAnalogInStatusSamplesLeft => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInStatusSamplesValid(HDWF hdwf, int * pcSamplesValid) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcSamplesValid);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInStatusSamplesValid");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInStatusSamplesValid(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcSamplesValid ? " pcSamplesValid=ptr" : " pcSamplesValid=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcSamplesValid) : 0;
    sprintf(msg, "< FDwfAnalogInStatusSamplesValid => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerAutoTimeoutSet(HDWF hdwf, double secTimeout) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double secTimeout);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerAutoTimeoutSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerAutoTimeoutSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " secTimeout=%.17g", (double)secTimeout); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, secTimeout) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerAutoTimeoutSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerChannelSet(HDWF hdwf, int idxChannel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerChannelSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerChannelSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerChannelSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerConditionSet(HDWF hdwf, DwfTriggerSlope trigcond) {
    typedef int (__cdecl *PFN)(HDWF hdwf, DwfTriggerSlope trigcond);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerConditionSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerConditionSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " trigcond=%lld", (long long)trigcond); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, trigcond) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerConditionSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerLevelSet(HDWF hdwf, double voltsLevel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double voltsLevel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerLevelSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerLevelSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " voltsLevel=%.17g", (double)voltsLevel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, voltsLevel) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerLevelSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerSourceSet(HDWF hdwf, TRIGSRC trigsrc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, TRIGSRC trigsrc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerSourceSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerSourceSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " trigsrc=%lld", (long long)trigsrc); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, trigsrc) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerSourceSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogInTriggerTypeSet(HDWF hdwf, TRIGTYPE trigtype) {
    typedef int (__cdecl *PFN)(HDWF hdwf, TRIGTYPE trigtype);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogInTriggerTypeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogInTriggerTypeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " trigtype=%lld", (long long)trigtype); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, trigtype) : 0;
    sprintf(msg, "< FDwfAnalogInTriggerTypeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutConfigure(HDWF hdwf, int idxChannel, int fStart) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int fStart);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutConfigure");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutConfigure(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fStart=%lld", (long long)fStart); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, fStart) : 0;
    sprintf(msg, "< FDwfAnalogOutConfigure => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutCount(HDWF hdwf, int * pcChannel) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcChannel);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutCount");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutCount(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcChannel ? " pcChannel=ptr" : " pcChannel=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcChannel) : 0;
    sprintf(msg, "< FDwfAnalogOutCount => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutMasterGet(HDWF hdwf, int idxChannel, int * pidxMaster) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int * pidxMaster);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutMasterGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutMasterGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pidxMaster ? " pidxMaster=ptr" : " pidxMaster=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, pidxMaster) : 0;
    sprintf(msg, "< FDwfAnalogOutMasterGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutMasterSet(HDWF hdwf, int idxChannel, int idxMaster) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int idxMaster);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutMasterSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutMasterSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxMaster=%lld", (long long)idxMaster); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, idxMaster) : 0;
    sprintf(msg, "< FDwfAnalogOutMasterSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeAmplitudeGet(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pvAmplitude) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pvAmplitude);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeAmplitudeGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeAmplitudeGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pvAmplitude ? " pvAmplitude=ptr" : " pvAmplitude=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pvAmplitude) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeAmplitudeGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeAmplitudeInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pMin, double * pMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pMin, double * pMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeAmplitudeInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeAmplitudeInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pMin ? " pMin=ptr" : " pMin=null");
    append_str(msg, sizeof(msg), pMax ? " pMax=ptr" : " pMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pMin, pMax) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeAmplitudeInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeAmplitudeSet(HDWF hdwf, int idxChannel, AnalogOutNode node, double vAmplitude) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double vAmplitude);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeAmplitudeSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeAmplitudeSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " vAmplitude=%.17g", (double)vAmplitude); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, vAmplitude) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeAmplitudeSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeEnableGet(HDWF hdwf, int idxChannel, AnalogOutNode node, int * pfMode) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, int * pfMode);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeEnableGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeEnableGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfMode ? " pfMode=ptr" : " pfMode=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pfMode) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeEnableGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeEnableSet(HDWF hdwf, int idxChannel, AnalogOutNode node, int fMode) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, int fMode);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeEnableSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeEnableSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fMode=%lld", (long long)fMode); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, fMode) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeEnableSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFrequencyGet(HDWF hdwf, int idxChannel, AnalogOutNode node, double * phzFrequency) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * phzFrequency);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFrequencyGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFrequencyGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phzFrequency ? " phzFrequency=ptr" : " phzFrequency=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, phzFrequency) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFrequencyGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFrequencyInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, double * phzMin, double * phzMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * phzMin, double * phzMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFrequencyInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFrequencyInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phzMin ? " phzMin=ptr" : " phzMin=null");
    append_str(msg, sizeof(msg), phzMax ? " phzMax=ptr" : " phzMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, phzMin, phzMax) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFrequencyInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFrequencySet(HDWF hdwf, int idxChannel, AnalogOutNode node, double hzFrequency) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double hzFrequency);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFrequencySet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFrequencySet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " hzFrequency=%.17g", (double)hzFrequency); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, hzFrequency) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFrequencySet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFunctionGet(HDWF hdwf, int idxChannel, AnalogOutNode node, FUNC * pfunc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, FUNC * pfunc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFunctionGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFunctionGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfunc ? " pfunc=ptr" : " pfunc=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pfunc) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFunctionGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFunctionInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, unsigned int * pfsfunc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, unsigned int * pfsfunc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFunctionInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFunctionInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfsfunc ? " pfsfunc=ptr" : " pfsfunc=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pfsfunc) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFunctionInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeFunctionSet(HDWF hdwf, int idxChannel, AnalogOutNode node, FUNC func) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, FUNC func);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeFunctionSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeFunctionSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " func=%lld", (long long)func); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, func) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeFunctionSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeOffsetGet(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pvOffset) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pvOffset);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeOffsetGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeOffsetGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pvOffset ? " pvOffset=ptr" : " pvOffset=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pvOffset) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeOffsetGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeOffsetInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pMin, double * pMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pMin, double * pMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeOffsetInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeOffsetInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pMin ? " pMin=ptr" : " pMin=null");
    append_str(msg, sizeof(msg), pMax ? " pMax=ptr" : " pMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pMin, pMax) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeOffsetInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeOffsetSet(HDWF hdwf, int idxChannel, AnalogOutNode node, double vOffset) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double vOffset);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeOffsetSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeOffsetSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " vOffset=%.17g", (double)vOffset); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, vOffset) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeOffsetSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodePhaseGet(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pdegreePhase) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pdegreePhase);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodePhaseGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodePhaseGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pdegreePhase ? " pdegreePhase=ptr" : " pdegreePhase=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pdegreePhase) : 0;
    sprintf(msg, "< FDwfAnalogOutNodePhaseGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodePhaseInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pdegreeMin, double * pdegreeMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * pdegreeMin, double * pdegreeMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodePhaseInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodePhaseInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pdegreeMin ? " pdegreeMin=ptr" : " pdegreeMin=null");
    append_str(msg, sizeof(msg), pdegreeMax ? " pdegreeMax=ptr" : " pdegreeMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, pdegreeMin, pdegreeMax) : 0;
    sprintf(msg, "< FDwfAnalogOutNodePhaseInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodePhaseSet(HDWF hdwf, int idxChannel, AnalogOutNode node, double degreePhase) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double degreePhase);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodePhaseSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodePhaseSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " degreePhase=%.17g", (double)degreePhase); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, degreePhase) : 0;
    sprintf(msg, "< FDwfAnalogOutNodePhaseSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeSymmetryGet(HDWF hdwf, int idxChannel, AnalogOutNode node, double * ppercentageSymmetry) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * ppercentageSymmetry);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeSymmetryGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeSymmetryGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), ppercentageSymmetry ? " ppercentageSymmetry=ptr" : " ppercentageSymmetry=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, ppercentageSymmetry) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeSymmetryGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeSymmetryInfo(HDWF hdwf, int idxChannel, AnalogOutNode node, double * ppercentageMin, double * ppercentageMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double * ppercentageMin, double * ppercentageMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeSymmetryInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeSymmetryInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), ppercentageMin ? " ppercentageMin=ptr" : " ppercentageMin=null");
    append_str(msg, sizeof(msg), ppercentageMax ? " ppercentageMax=ptr" : " ppercentageMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, ppercentageMin, ppercentageMax) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeSymmetryInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutNodeSymmetrySet(HDWF hdwf, int idxChannel, AnalogOutNode node, double percentageSymmetry) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, AnalogOutNode node, double percentageSymmetry);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutNodeSymmetrySet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutNodeSymmetrySet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " node=%lld", (long long)node); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " percentageSymmetry=%.17g", (double)percentageSymmetry); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, node, percentageSymmetry) : 0;
    sprintf(msg, "< FDwfAnalogOutNodeSymmetrySet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutRunGet(HDWF hdwf, int idxChannel, double * psecRun) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double * psecRun);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutRunGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutRunGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), psecRun ? " psecRun=ptr" : " psecRun=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, psecRun) : 0;
    sprintf(msg, "< FDwfAnalogOutRunGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutRunInfo(HDWF hdwf, int idxChannel, double * psecMin, double * psecMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double * psecMin, double * psecMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutRunInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutRunInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), psecMin ? " psecMin=ptr" : " psecMin=null");
    append_str(msg, sizeof(msg), psecMax ? " psecMax=ptr" : " psecMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, psecMin, psecMax) : 0;
    sprintf(msg, "< FDwfAnalogOutRunInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutRunSet(HDWF hdwf, int idxChannel, double secRun) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double secRun);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutRunSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutRunSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " secRun=%.17g", (double)secRun); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, secRun) : 0;
    sprintf(msg, "< FDwfAnalogOutRunSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutRunStatus(HDWF hdwf, int idxChannel, double * psecRun) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, double * psecRun);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutRunStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutRunStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), psecRun ? " psecRun=ptr" : " psecRun=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, psecRun) : 0;
    sprintf(msg, "< FDwfAnalogOutRunStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutTriggerSourceGet(HDWF hdwf, int idxChannel, TRIGSRC * ptrigsrc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, TRIGSRC * ptrigsrc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutTriggerSourceGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutTriggerSourceGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), ptrigsrc ? " ptrigsrc=ptr" : " ptrigsrc=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, ptrigsrc) : 0;
    sprintf(msg, "< FDwfAnalogOutTriggerSourceGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutTriggerSourceInfo(HDWF hdwf, int idxChannel, int * pfstrigsrc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, int * pfstrigsrc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutTriggerSourceInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutTriggerSourceInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfstrigsrc ? " pfstrigsrc=ptr" : " pfstrigsrc=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, pfstrigsrc) : 0;
    sprintf(msg, "< FDwfAnalogOutTriggerSourceInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfAnalogOutTriggerSourceSet(HDWF hdwf, int idxChannel, TRIGSRC trigsrc) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int idxChannel, TRIGSRC trigsrc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfAnalogOutTriggerSourceSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfAnalogOutTriggerSourceSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " idxChannel=%lld", (long long)idxChannel); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " trigsrc=%lld", (long long)trigsrc); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, idxChannel, trigsrc) : 0;
    sprintf(msg, "< FDwfAnalogOutTriggerSourceSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDeviceClose(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDeviceClose");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDeviceClose(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfDeviceClose => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDeviceCloseAll(void) {
    typedef int (__cdecl *PFN)(void);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDeviceCloseAll");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDeviceCloseAll(");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp() : 0;
    sprintf(msg, "< FDwfDeviceCloseAll => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDeviceOpen(int idxDevice, HDWF * phdwf) {
    typedef int (__cdecl *PFN)(int idxDevice, HDWF * phdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDeviceOpen");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDeviceOpen(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phdwf ? " phdwf=ptr" : " phdwf=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, phdwf) : 0;
    sprintf(msg, "< FDwfDeviceOpen => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDeviceReset(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDeviceReset");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDeviceReset(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfDeviceReset => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalIOOutputEnableGet(HDWF hdwf, unsigned int * pfsOutputEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int * pfsOutputEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalIOOutputEnableGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalIOOutputEnableGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfsOutputEnable ? " pfsOutputEnable=ptr" : " pfsOutputEnable=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfsOutputEnable) : 0;
    sprintf(msg, "< FDwfDigitalIOOutputEnableGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalIOOutputEnableSet(HDWF hdwf, unsigned int fsOutputEnable) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int fsOutputEnable);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalIOOutputEnableSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalIOOutputEnableSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fsOutputEnable=%lld", (long long)fsOutputEnable); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fsOutputEnable) : 0;
    sprintf(msg, "< FDwfDigitalIOOutputEnableSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalIOOutputSet(HDWF hdwf, unsigned int fsOutput) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int fsOutput);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalIOOutputSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalIOOutputSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fsOutput=%lld", (long long)fsOutput); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fsOutput) : 0;
    sprintf(msg, "< FDwfDigitalIOOutputSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalIOReset(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalIOReset");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalIOReset(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfDigitalIOReset => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInBitsInfo(HDWF hdwf, int * pnBits) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pnBits);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInBitsInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInBitsInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnBits ? " pnBits=ptr" : " pnBits=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pnBits) : 0;
    sprintf(msg, "< FDwfDigitalInBitsInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInClockSourceGet(HDWF hdwf, DwfDigitalInClockSource * pv) {
    typedef int (__cdecl *PFN)(HDWF hdwf, DwfDigitalInClockSource * pv);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInClockSourceGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInClockSourceGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pv ? " pv=ptr" : " pv=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pv) : 0;
    sprintf(msg, "< FDwfDigitalInClockSourceGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInClockSourceInfo(HDWF hdwf, int * pfsDwfDigitalInClockSource) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfsDwfDigitalInClockSource);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInClockSourceInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInClockSourceInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfsDwfDigitalInClockSource ? " pfsDwfDigitalInClockSource=ptr" : " pfsDwfDigitalInClockSource=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfsDwfDigitalInClockSource) : 0;
    sprintf(msg, "< FDwfDigitalInClockSourceInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInClockSourceSet(HDWF hdwf, DwfDigitalInClockSource v) {
    typedef int (__cdecl *PFN)(HDWF hdwf, DwfDigitalInClockSource v);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInClockSourceSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInClockSourceSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " v=%lld", (long long)v); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, v) : 0;
    sprintf(msg, "< FDwfDigitalInClockSourceSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInConfigure(HDWF hdwf, int fReconfigure, int fStart) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int fReconfigure, int fStart);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInConfigure");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInConfigure(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fReconfigure=%lld", (long long)fReconfigure); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fStart=%lld", (long long)fStart); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fReconfigure, fStart) : 0;
    sprintf(msg, "< FDwfDigitalInConfigure => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInDividerGet(HDWF hdwf, unsigned int * pdiv) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int * pdiv);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInDividerGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInDividerGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pdiv ? " pdiv=ptr" : " pdiv=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pdiv) : 0;
    sprintf(msg, "< FDwfDigitalInDividerGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInDividerInfo(HDWF hdwf, unsigned int * pdivMax) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int * pdivMax);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInDividerInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInDividerInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pdivMax ? " pdivMax=ptr" : " pdivMax=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pdivMax) : 0;
    sprintf(msg, "< FDwfDigitalInDividerInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInDividerSet(HDWF hdwf, unsigned int div) {
    typedef int (__cdecl *PFN)(HDWF hdwf, unsigned int div);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInDividerSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInDividerSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " div=%lld", (long long)div); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, div) : 0;
    sprintf(msg, "< FDwfDigitalInDividerSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInInternalClockInfo(HDWF hdwf, double * phzFreq) {
    typedef int (__cdecl *PFN)(HDWF hdwf, double * phzFreq);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInInternalClockInfo");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInInternalClockInfo(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), phzFreq ? " phzFreq=ptr" : " phzFreq=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, phzFreq) : 0;
    sprintf(msg, "< FDwfDigitalInInternalClockInfo => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInReset(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInReset");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInReset(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfDigitalInReset => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInSampleFormatGet(HDWF hdwf, int * pnBits) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pnBits);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInSampleFormatGet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInSampleFormatGet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pnBits ? " pnBits=ptr" : " pnBits=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pnBits) : 0;
    sprintf(msg, "< FDwfDigitalInSampleFormatGet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInSampleFormatSet(HDWF hdwf, int nBits) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int nBits);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInSampleFormatSet");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInSampleFormatSet(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " nBits=%lld", (long long)nBits); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, nBits) : 0;
    sprintf(msg, "< FDwfDigitalInSampleFormatSet => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatus(HDWF hdwf, int fReadData, DwfState * psts) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int fReadData, DwfState * psts);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatus");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatus(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    { char b[64]; sprintf(b, " fReadData=%lld", (long long)fReadData); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), psts ? " psts=ptr" : " psts=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, fReadData, psts) : 0;
    sprintf(msg, "< FDwfDigitalInStatus => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatusAutoTriggered(HDWF hdwf, int * pfAuto) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pfAuto);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatusAutoTriggered");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatusAutoTriggered(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfAuto ? " pfAuto=ptr" : " pfAuto=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pfAuto) : 0;
    sprintf(msg, "< FDwfDigitalInStatusAutoTriggered => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatusData(HDWF hdwf, void * rgData, int countOfDataBytes) {
    typedef int (__cdecl *PFN)(HDWF hdwf, void * rgData, int countOfDataBytes);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatusData");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatusData(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), rgData ? " rgData=ptr" : " rgData=null");
    { char b[64]; sprintf(b, " countOfDataBytes=%lld", (long long)countOfDataBytes); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, rgData, countOfDataBytes) : 0;
    sprintf(msg, "< FDwfDigitalInStatusData => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatusIndexWrite(HDWF hdwf, int * pidxWrite) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pidxWrite);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatusIndexWrite");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatusIndexWrite(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pidxWrite ? " pidxWrite=ptr" : " pidxWrite=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pidxWrite) : 0;
    sprintf(msg, "< FDwfDigitalInStatusIndexWrite => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatusSamplesLeft(HDWF hdwf, int * pcSamplesLeft) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcSamplesLeft);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatusSamplesLeft");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatusSamplesLeft(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcSamplesLeft ? " pcSamplesLeft=ptr" : " pcSamplesLeft=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcSamplesLeft) : 0;
    sprintf(msg, "< FDwfDigitalInStatusSamplesLeft => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalInStatusSamplesValid(HDWF hdwf, int * pcSamplesValid) {
    typedef int (__cdecl *PFN)(HDWF hdwf, int * pcSamplesValid);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalInStatusSamplesValid");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalInStatusSamplesValid(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcSamplesValid ? " pcSamplesValid=ptr" : " pcSamplesValid=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf, pcSamplesValid) : 0;
    sprintf(msg, "< FDwfDigitalInStatusSamplesValid => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfDigitalOutReset(HDWF hdwf) {
    typedef int (__cdecl *PFN)(HDWF hdwf);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfDigitalOutReset");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfDigitalOutReset(");
    { char b[64]; sprintf(b, " hdwf=%lld", (long long)hdwf); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(hdwf) : 0;
    sprintf(msg, "< FDwfDigitalOutReset => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnum(ENUMFILTER enumfilter, int * pcDevice) {
    typedef int (__cdecl *PFN)(ENUMFILTER enumfilter, int * pcDevice);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnum");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnum(");
    { char b[64]; sprintf(b, " enumfilter=%lld", (long long)enumfilter); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pcDevice ? " pcDevice=ptr" : " pcDevice=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(enumfilter, pcDevice) : 0;
    sprintf(msg, "< FDwfEnum => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnumDeviceIsOpened(int idxDevice, int * pfIsUsed) {
    typedef int (__cdecl *PFN)(int idxDevice, int * pfIsUsed);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnumDeviceIsOpened");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnumDeviceIsOpened(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pfIsUsed ? " pfIsUsed=ptr" : " pfIsUsed=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, pfIsUsed) : 0;
    sprintf(msg, "< FDwfEnumDeviceIsOpened => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnumDeviceName(int idxDevice, char *szDeviceName) {
    typedef int (__cdecl *PFN)(int idxDevice, char *szDeviceName);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnumDeviceName");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnumDeviceName(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " szDeviceName=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, szDeviceName) : 0;
    sprintf(msg, "< FDwfEnumDeviceName => %d", r);
    { char b[600]; const char* s = szDeviceName ? szDeviceName : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szDeviceName=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnumDeviceType(int idxDevice, DEVID * pDeviceId, DEVVER * pDeviceRevision) {
    typedef int (__cdecl *PFN)(int idxDevice, DEVID * pDeviceId, DEVVER * pDeviceRevision);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnumDeviceType");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnumDeviceType(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), pDeviceId ? " pDeviceId=ptr" : " pDeviceId=null");
    append_str(msg, sizeof(msg), pDeviceRevision ? " pDeviceRevision=ptr" : " pDeviceRevision=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, pDeviceId, pDeviceRevision) : 0;
    sprintf(msg, "< FDwfEnumDeviceType => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnumSN(int idxDevice, char *szSN) {
    typedef int (__cdecl *PFN)(int idxDevice, char *szSN);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnumSN");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnumSN(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " szSN=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, szSN) : 0;
    sprintf(msg, "< FDwfEnumSN => %d", r);
    { char b[600]; const char* s = szSN ? szSN : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szSN=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfEnumUserName(int idxDevice, char *szUserName) {
    typedef int (__cdecl *PFN)(int idxDevice, char *szUserName);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfEnumUserName");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfEnumUserName(");
    { char b[64]; sprintf(b, " idxDevice=%lld", (long long)idxDevice); append_str(msg, sizeof(msg), b); }
    append_str(msg, sizeof(msg), " szUserName=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(idxDevice, szUserName) : 0;
    sprintf(msg, "< FDwfEnumUserName => %d", r);
    { char b[600]; const char* s = szUserName ? szUserName : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szUserName=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfGetLastError(DWFERC * pdwferc) {
    typedef int (__cdecl *PFN)(DWFERC * pdwferc);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfGetLastError");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfGetLastError(");
    append_str(msg, sizeof(msg), pdwferc ? " pdwferc=ptr" : " pdwferc=null");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(pdwferc) : 0;
    sprintf(msg, "< FDwfGetLastError => %d", r);
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfGetLastErrorMsg(char *szError) {
    typedef int (__cdecl *PFN)(char *szError);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfGetLastErrorMsg");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfGetLastErrorMsg(");
    append_str(msg, sizeof(msg), " szError=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(szError) : 0;
    sprintf(msg, "< FDwfGetLastErrorMsg => %d", r);
    { char b[600]; const char* s = szError ? szError : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szError=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}

extern "C" int __cdecl FDwfGetVersion(char *szVersion) {
    typedef int (__cdecl *PFN)(char *szVersion);
    static PFN fp = NULL;
    if (!fp) fp = (PFN)resolve_real("FDwfGetVersion");
    char msg[2048]; msg[0] = 0;
    sprintf(msg, "> FDwfGetVersion(");
    append_str(msg, sizeof(msg), " szVersion=str");
    append_str(msg, sizeof(msg), " )");
    logline(msg);
    int r = fp ? fp(szVersion) : 0;
    sprintf(msg, "< FDwfGetVersion => %d", r);
    { char b[600]; const char* s = szVersion ? szVersion : ""; char q[512]; size_t i, j = 0; for (i = 0; s[i] && j < 500 && i < 400; i++) { unsigned char c = (unsigned char)s[i]; if (c == '\\') { q[j++]='\\'; q[j++]='\\'; } else if (c >= 32 && c < 127) { q[j++]=c; } else { q[j++]='?'; } } q[j]=0; sprintf(b, " szVersion=\"%s\"", q); append_str(msg, sizeof(msg), b); }
    logline(msg);
    return r;
}
