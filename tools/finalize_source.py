import os, re, shutil, sys
src=sys.argv[1]; dst=sys.argv[2]
if os.path.exists(dst): shutil.rmtree(dst)
os.makedirs(dst)
# ---------- mapping ----------
TYPE = {
 'yaFVCbxjsiXTtPxCDVTklkyJRQru':'Program',
 'HparuPacyGkXFxabDfTGbcNSVTGcA':'MainForm',
 'GHIeJIIhPbuwznuKIRfNdfesAcLk':'AnalogDiscoveryDevice',
 'tnKErEgKbcCkWVFzdXgpeGFppfuh':'MeasurementEngine',
 'hLhOPDkfoqhifhUcZirFByjLAxZiA':'CalibrationData',
 'PzUlrMPPZyNNtkCwwXCsNvbKyauK':'PhaseCompensationTables',
 'rwscEaGCMmgyWONuFghyipxdwaaT':'StringHash',
 'DnVAwEZISHmxROHEuipefLRdTvZe':'MainSettings',
 'QfXMrWoookIQhOQpopYlASCBtTYQ':'ChartSetting',
 'dYJWAtTlPzcYEdljhNhOhTWkXQFR':'ChartSettingList',
 'yQZJyRBBJHRYhftgYEeeofpKChkK':'SettingsKeyAttribute',
 'ngKAXFDkgLCsauqeBsLkCLyedZRg':'SettingsItemBase',
 'mBfHNtimAGbdwGZfavSCiCZesCcDE':'SettingsList',
 'jtJBXfWzAiQEVqNPCPjvvKiBDzXG':'AppSettings',
 'zLLdrIdGghiDsFBCsFhZDgZDzVipA':'AppConfigFile',
 'MBJstmXrYPXxwwHGYlLstAqYBtv':'UnitFormatter',
 'tKherAanICOQQLmwCHtAusgCAJrcb':'SweepMath',
 'phFcGGfWIYOwZoaPJIFQSFJVnyxoA':'AppInfo',
 'GQOuLIyXUmxUYtcMrGZsqKGovUhG':'StatusBarHelper',
 'dJLsazervkobPmlQbygVxDHsIJae':'Fft',
 'lLIgzGXjzqQGgneEPjesRcfryfQA':'DwfAnalogOut',
 'rjPXsFtFyjFNIegiZYPJpQekrMgDA':'DwfAnalogIn',
 'IPOcUFrrSwutFzzZWRFvZbWMQLgN':'DwfDigitalIo',
 'yZiDNLzBWbawlIFIkjFDxuQUtdHq':'DwfAnalogIo',
 'SNzdgrKgFYsBRKHtKONpIXBhrUODc':'DwfDevice',
 'gUYvSizAvgXLpsujXfOFDQpIeOGDA':'UnitOption',
 'AaSxhnEtShaKErJkhuzEQsgTyVOe':'DataItem',
 'tuxmkENhMZAHmJEmfrIWkRcuOcGw':'DataSeries',
 'HiZTGOLZCgbEACHYUqiIsjyUJUsf':'TraceData',
 'nFVqAJLAHzoNgFUqKkfThjaJHGLO':'ChartPoint',
 'qmFFywAKLPwlcNEUtzhszLEJInOR':'LcrMeasurementWorker',
 'rtMNFbAUNfCUzVMnArZwHVuBUqGf':'SweepMeasurementWorker',
 'agOAuZcSwgmGAaMzXEAjWBxABbkN':'LcrModeView',
 'uhGFSQbdQEDnkAQXcPShoVuxsGbhb':'ImpedanceModeView',
 'nEHCoFAoyKkiDJyVRZuYGxijFvZdA':'ImpedanceChart',
 'YBTjJhEyhFuHYpYhhaUVdNwSuYxab':'ScopeView',
 'XsDuzwWqgaXbqquGoSnJqtCBlVsC':'TraceSettingsRow',
 'YLjfBOMfaGVGXklFQhThoVZkaojU':'DataItemList',
 'XibYBuwGnotzRRTKkqTcnExGuROD':'LcrDataGrid',
 'SEIRqrmgCUIllUdteyxakgiMCRiiA':'FrequencyReadout',
 'OsxksaSZVmJGcDdtUIoIcEohhlyQ':'ParameterReadout',
 'gqkqilfuNUDvfNMiekVJHpvyvLwk':'DeviceStatusView',
 'XBRIXtIPckPCCLPHrkMwwYmkAUC':'ThemedCheckBox',
 'GxGaWVumErniYyQPXJBHoYTzeEJU':'AppImages',
 'PonDMPJcATvirTBaIRmeiuuspjHGb':'AboutResources',
 'YDqSvGuQuYMgPWFaqerVCzKdypiKA':'AboutForm',
 'sYfwsfXXyMrZRjhpVqZjMKmeBMGo':'SettingsForm',
 'KyXKixqyFgCfQrHYGJpjJCoJvDZt':'ReferenceResistorForm',
 'ilaYOYwjTgwvqwGsaONgllyOMSah':'CalibrationModeForm',
 'PCZSdLkBuvAZNiNypoPUJQIzeVyP':'ErrorDialogForm',
 'uptiqovaWYgxUlctFGGniQnXnKkP':'AnalogDiscoveryException',
 'yCbHKdSWOSFmxhKEkaHiVTEPGxlz':'DeviceConnectedEventArgs',
 'hSrbTokTtkkGIfgaoFRqqfSVnovz':'DeviceErrorEventArgs',
 'YtDSRLKBKLuNwRvxxiOxTQpOARyh':'MeasurementCompletedEventArgs',
 'njISvSQjmYOmlLRjOwzCxzBAbNcy':'MeasurementProgressEventArgs',
}
MEMBER = {
 # Settings attribute
 'WlkrIynYqseivanDFZcTzlzDLsSd':'Key',
 # SettingsItemBase
 'ZGZazaCtySWbFhJTmfprZVaTDikT':'Id',
 'igkoVAAJdYMZIPafnyNIEPTcZTzl':'Index',
 'qVHxjkIlSEHqanUIIxSEJvsaWPTl':'Save',
 'GULSUzLCURneXuntpDZpuIhEVuZd':'Load',
 'FXnkKhcgvmCsqWSxhRtkFFMwZXYk':'GetSectionName',
 # MainSettings
 'XgiGSsHLMLDUBxJYAQfsMFuXrvCE':'StartFrequency',
 'DaIfYPFJSMkUXcsxoZurmFFAcCMy':'StopFrequency',
 'oKaIQsYpbZRLlJyINLGCcibhWsZn':'CenterFrequency',
 'vJIklnvaWtyKBwZsmDHyGhYLqCzf':'SpanFrequency',
 'XrxxFCKFxyhafnSwGZLpYxfQhjUk':'MaxAmplitudeIndex',
 'rtBfJQvgLnEOaeJKXVGOmbXyiyvS':'Samples',
 'xdrEFqAzkxCoXLTgMPmfgjPkKJQYB':'UseCalibration',
 'bePIuokBVydLqHTzxlbvgYLFoxLPb':'UsePhaseCompensation',
 'hCeQPDscMSdQFMysObZDyIMyjTRk':'CalibrationStart',
 'bLKAWAdKVfetRJKNQBATmZqlAiFPA':'CalibrationEnd',
 'nNdMQzRpaQOTmLiCTVLsNwMixaUS':'IsReferenceCalibration',
 'fjSIvMQPowiVATxMGyGcjrmzEiDN':'Shunt1Limit',
 'EYcBpLZFqtTSBwKyNnJcqyIjJzDi':'Shunt2Limit',
 'sfKNcxZNYhVUEQJFkfSghGDCgOIxA':'Shunt0',
 'iTcmOgcUdPxgWjsysaeEuKYHdpKf':'Shunt1',
 'gxxdwCGMhsirEJqDRjEsMDIGOeBu':'Shunt2',
 'ZmZjYLREvCIGxnyETNnPmfPfIuuS':'Speed',
 'PWHpEDLWOibocdoiGBNsiOpzqXPdb':'Reference',
 'aebayuQhWwXfKpQjWqHjbhmvNbNk':'UseActivePlugIn',
 'LWEFqEELhgVTvhwGtpXwqHXYAqRTA':'PassiveShunt',
 'xEzHSqiSHNflMrJhMnzhtBUouKnoA':'Gain',
 # ChartSetting
 'IEoZBMNqzIlHdPSpJkamwBdEHDik':'Identity',
 'mKnceOFzVrgYjMXBpvZtfoXgmlkHb':'GroupId',
 'SLSaewckcMcTOkrMPSmKCoUjKHNm':'ShortCode',
 'kGGrBycTCUkHPtWEvPGpbJTFnJLW':'Enabled',
 'RaqByEZCNbADOphLUBzdfzyabrHz':'Color',
 'jkwUolygeBtUyXtzpbNhSrjGwWXQ':'Width',
 'GEiEiTcAMNaQuFxsOhIBFdatDlYxA':'MaxScaleIndex',
 'uXCxNZZpuNPQbGxaxidtojuYLCLq':'MinScaleIndex',
 'xFWLyfzsMkeTOSdHWffYBJUtutTg':'LinLogIndex',
 'bexxCkLhNclUrfQBtnUrMNOgZiqy':'LeftRightIndex',
 'sTjjFKpHQObVHLmZbtbHENhFxaLB':'PlotNegative',
 # settings holder
 'CYogMlWcDbEYrZKQcnSUwZkNrGNe':'Main',
 'HVeFgLNssGTcACdUJBsNjBqgyQvf':'Charts',
 'wWoRkhnxLkZOfXiyerKAIRvxvPoK':'LoadFromConfig',
 'POCgPajDiRaxGyKzXzyhfWIuDPHL':'SaveToConfig',
 # MeasurementEngine public API
 'KAqNzkCRzyctQisniGtVogoErwdb':'GetCalibrationGain',
 'rcibcjdFNDYMxmdxEIYLfRghKTkOA':'SetCalibrationGain',
 'mMDnNOxHoMdqDsObnYrAqzlQfItv':'LoadCalibration',
 'VcBVoHPhUZPxfTgVLhyykrIEOgLE':'SaveCalibration',
 'qGQUpqetmkpLBxryyqgcENXNfaAn':'BuildCalibrationData',
 'CAnchDjrDTcgDdThunEYeQMbTXIfB':'GetPhaseCompensation',
 'YizzxZVfaSgZvQGTqhDtocpApVaD':'GetCalibrationDescription',
 'JjjAfpHOdQyDcmArwwmXnrKWLByT':'ApplyCalibration',
 # worker public API
 'jlBhcTFwlSsKBtaciDwGaRzSuvyxA':'StartMeasurement',
 'uxahkYbnTfalIwzuqfDTurHfDVcFA':'StopMeasurement',
 'VPVaFzCHilSIOghpSbfraTjkNtjn':'SetFrequency',
 # view public helpers
 'vmdCtIJngrWzDylqMfFGDmvrJdRGA':'AttachDevice',
 # AppSettings
 'wNmPIrqxSvopfOrohGwvvIHjgXsN':'Main',
 'LPXTzOlQllBIxKYBRgXjIjrYniJJ':'Charts',
 # Device event arg props
 'AHMcClbMtqHRnIseeyvtlAwpYKvGA':'ErrorMessage',
 'OfnyqLUEnwlWGZSSarPzuJoKAqQH':'Series',
}
# AnalogDiscoveryDevice public-ish API (method names globally unique)
MEMBER.update({
 'XsmFnFvrVHDahvBJDqHEqaHOsSHk':'EnableDefaultPowerSupplies',
 'AHbYyNVzmzLteEcSDwsvMJTnrHMp':'ConfigurePowerSupplies',
 'zqYETpcNRWbXssZShiRUOULoajpgb':'DisablePowerSupplies',
 'AkufKROjZdwukSfjdYDdCzjTlicp':'ConfigureAnalogIn',
 'WUyHjXDRKtRgCBiJttTeJxnedEgG':'AbortAcquisition',
 'ssjZRbZahuXxRdILWRcTiaJnrBXh':'ConfigureAnalogInFrequency',
 'bygBJhPbwgFwCQlKzaHMrsHSTqpr':'ReadAnalogInSamples',
 'RqOmQlLFgMSUIFdKjXRemwpMJSGW':'ConfigureAnalogOut',
 'ouXeuDMpyNuSXDbbLqQNNRsmQLD':'UpdateAnalogOut',
 'DXHgZLsapXaQaDGOMjmZZejqQmyNA':'EnableAnalogOut',
 'yJbYKdwDCbkyuaGWkcKckIBHFYMl':'DisableAnalogOut',
 'QDqglLdYaIgnzFrRAnNkMMSsYJpr':'AcquireAveragedSamples',
 'aAIvkMTwOWtyOJOIkGEEInXXKnbv':'GetMaxSampleRate',
 'jgqsXJTBVZdAGacfPiEtCMEzFTTfb':'SetAnalogInRange',
 'qbAflXqMqXbtbXlauJtkYiRttklR':'ConfigureDigitalOutputs',
 'ojWBAGmYcWWHJlkaTCFVojJeKmWL':'SetDigitalOutputs',
 'bGcOivObHOIDphcjFZdCBYkCHjowA':'DeviceConnected',
 'YwttieFAwERGQlMAGuhzCNcGIjYd':'DeviceError',
 'NdrzmJgIBBgtPtjAZFBOujnSxdKb':'Main',
})
# rename helper: whole identifiers
def replace_ident(text, mapping):
    if not mapping: return text
    pat = re.compile(r'(?<![A-Za-z0-9_])(' + '|'.join(re.escape(k) for k in sorted(mapping, key=len, reverse=True)) + r')(?![A-Za-z0-9_])')
    return pat.sub(lambda m: mapping[m.group(1)], text)
# materialize all files
for root, dirs, files in os.walk(src):
    rel = os.path.relpath(root, src)
    if rel.startswith('bin') or rel.startswith('obj'): continue
    os.makedirs(os.path.join(dst, rel), exist_ok=True)
    for fn in files:
        if fn.endswith(('.cs', '.resx', '.ico', '.config')):
            shutil.copyfile(os.path.join(root, fn), os.path.join(dst, rel, fn))
# App.config from the untouched original release
orig_cfg = sys.argv[3]
shutil.copyfile(orig_cfg, os.path.join(dst, 'App.config'))
# rename + replace contents
renames = dict(TYPE)
for root, dirs, files in os.walk(dst):
    for fn in files:
        p = os.path.join(root, fn)
        base, ext = os.path.splitext(fn)
        newbase = renames.get(base, base)
        data = None
        if ext in ('.cs', '.resx', '.config'):
            data = open(p, encoding='utf-8-sig').read()
            data = replace_ident(data, TYPE)
            data = replace_ident(data, MEMBER)
            open(p, 'w', encoding='utf-8').write(data)
        if newbase != base:
            np = os.path.join(root, newbase + ext)
            os.replace(p, np)
print('types renamed:', len(TYPE), 'members renamed:', len(MEMBER))
