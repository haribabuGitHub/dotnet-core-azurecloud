import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { UtilitiesComponent } from './utilities.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [
    {
      path: 'systemparameter', data: { title: 'generalsystemparm' },
      loadChildren: () => import('./generalsystemparameter/generalsystemparameter.module').then(m => m.GeneralsystemparameterModule)
    },
    {
      path: 'paymentparameter', data: { title: 'paymentsetupparm' },
      loadChildren: () => import('./paymentparameter/paymentparameter.module').then(m => m.PaymentparameterModule)
    },
    {
      path: 'lineofbusiness', data: { title: 'lobparameter' },
      loadChildren: () => import('./lobparametersetup/lobparametersetup.module')
        .then(m => m.LobparametersetupModule)
    },
    {
      path: 'coderelationship', data: { title: 'coderelationshipparm' },
      loadChildren: () => import('./coderelationship/coderelationship.module')
        .then(m => m.CoderelationshipModule)
    },
	  {
      path: 'maintenancemode', data: { title: 'maintenancemode' },
      loadChildren: () => import('./maintenancemode/maintenancemode.module')
        .then(m => m.MaintenancemodeModule)
    },
    {
      path: 'leaveplan', data: { title: 'leaveplan' },
      loadChildren: () => import('./leaveplan/leaveplan.module')
        .then(m => m.LeavePlanModule)
    },
	{
      path: 'reportaccessrights', data: { title: 'reportaccessrights' },
      loadChildren: () => import('./reportaccessrights/reportaccessrights.module').then(m => m.ReportaccessrightsModule)
    },
    {
      path: 'exchangeratesetup', data: { title: 'exchangeratesetupparm' },
      loadChildren: () => import('./exchangeratesetup/exchangeratesetup.module')
        .then(m => m.ExchangeratesetupModule)
    },
	{
      path: 'worklossrestrictions', data: { title: 'worklossrestrictionsparm' },
      loadChildren: () => import('./worklossrestrictions/worklossrestrictions.module')
        .then(m => m.WorklossrestrictionsModule)
    },
    {
      path: 'supplementaldata', data: { title: 'supplementaldata', tabletype: '6' },
      loadChildren: () => import('./supplementaldata/supplemental.module').then(m => m.SupplementalModule)
    },
    {
      path: 'juristables', data: { title: 'jurisdictional', tabletype: '9' },
      loadChildren: () => import('./supplementaldata/juristables.module').then(m => m.JuristablesModule)
    },
    {
      path: 'admintables', data: { title: 'administrative', tabletype: '8' },
      loadChildren: () => import('./supplementaldata/admintables.module').then(m => m.Admintables)
    },
    {
      path: 'systemadmintables', data: { title: 'sadministrative', tabletype: '8' },
      loadChildren: () => import('./supplementaldata/systemadmintables.module').then(m => m.SystemAdmintables)
    },
    {
      path: 'global360', data: { title: 'global360parm' },
      loadChildren: () => import('./global360/global360.module').then(m => m.Global360Module)
    },
    {
      path: 'scripteditor', data: { title: 'scripteditor' },
      loadChildren: () => import('./script-editor/script-editor.module').then(m => m.ScriptEditorModule)
    },
    {
      path: 'localization', data: { title: 'localizationsetup' },
      loadChildren: () => import('./localization/localization.module').then(m => m.LocalizationModule)
    },
    {
      path: '', data: { title: 'thirdpartysetup' },
      loadChildren: () => import('./third-party-setup/third-party-setup.module').then(m => m.ThirdPartySetupModule)
    },
    {
      path: 'autofroiaccordsetup', data: { title: 'autofroiaccordsetup' },
      loadChildren: () => import('./auto-froi-accord/auto-froi-accord.module').then(m => m.AutoFroiAccordModule)
    },
    {
      path: 'autoassignadjustercustomization', data: { title: 'autoassignadjustercustomization' },
      loadChildren: () => import('./autoassignadjustercustomization/autoassignadjustercustomization.module').then(m => m.AutoassignadjustercustomizationModule)
    },
    {
      path: 'nccistatemappings', data: { title: 'nccistaemappingsparm' },
      loadChildren: () => import('./nccicodeandstaterelationship/nccicodeandstaterelationship.module').then(m => m.NccicodeandstaterelationshipModule)
    },
    {
      path: 'flmaxrate', data: { title: 'flmaxrateparm' },
      loadChildren: () => import('./flmaxrate/flmaxrate.module').then(m => m.FlmaxrateModule)
    },
	    {   
      path: 'checkstubtext', data: { title: 'checkstubtextsetupparm' },
      loadChildren: () => import('./checkstubtext/checkstubtext.module').then(m => m.CheckstubtextModule)
    },
    {   
      path: 'claimtypevsacordform', data: { title: 'claimtypevsacordformparm' },
      loadChildren: () => import('./claimtypevsacordform/claimtypevsacordform.module').then(m => m.ClaimtypevsacordformModule)
    },
    {
      path: 'hippaactivitylogs', data: { title: 'activitylogsetupparm' },
      loadChildren: () => import('./activitylogs/activitylog.module').then(m => m.ActivityLogModule)
    },
    {
      path: 'claimsactivitylog', data: { title: 'claimsactivitylogsetupparm' },
      loadChildren: () => import('./claimsactivitylog/claimsactivitylog.module').then(m => m.ClaimsactivitylogModule)
    },
	  {
      path: 'querydesigner', data: { title: 'querydesignerparm' },
      loadChildren: () => import('./querydesigner/querydesigner.module')
        .then(m => m.QuerydesignerModule)
    },
	{
      path: 'autodiary', data: { title: 'autodiaryparm' },
      loadChildren: () => import('./autodiary/autodiary.module')
        .then(m => m.AutodiaryModule)
    },
    {
      path: 'occurenceparameter', data: { title: 'occurencesetupparm' },
      loadChildren: () => import('./occurenceparameter/occurenceparameter.module').then(m => m.OccurenceparameterModule)
      },
	  {
      path: 'preparerinfo',
      loadChildren: () => import('./froijurispreparerinfo/froi-juris-preparerinfo.module').then(m => m.FroiJurisPreparerinfoModule)
    },
    {
      path: 'claimtypechangeoptions', data: { title: 'claimtypechangeoptionsetup' },
      loadChildren: () => import('./claimtype-changeoption/claimtype-changeoption.module').then(m => m.ClaimtypeChangeoptionModule)
    },
	{   
      path: 'clientinformationsetup', data: { title: 'clientinformation' },
      loadChildren: () => import('./clientinformationsetup/clientinformationsetup.module').then(m => m.ClientinformationsetupModule)
    }, 
    {   
        path: 'diaryutilities', data: { title: 'diaryutilities' },
        loadChildren: () => import('./diaryutilities/diaryutilities.module').then(m => m.DiaryutilitiesModule)
      }, 
      {   
        path: 'transreservemappings', data: { title: 'transreservemappingparm' },
        loadChildren: () => import('./transreservemapping/transreservemapping.module').then(m => m.TransreservemappingModule)
      },
      {
        path: 'oshareportqueue', data: { title: 'oshareportparm' },
        loadChildren: () => import('./oshareports/oshareportqueue.module').then(m => m.OshaReportModule)
      },
      {
        path: 'oshaavailablereport', data: { title: 'oshaavailablereportparm' },
        loadChildren: () => import('./oshareports/oshaavailablereport.module').then(m => m.OshaAvailableReportModule)

      },
      {
        path: 'iaiabcfunds', data: { title: 'iaiabcfundsparm' },
        loadChildren: () => import('./iaiabcfunds/iaiabcfunds.module').then(m => m.IaiabcfundsModule)
      },
      {
        path: 'taskmanager', data: { title: 'taskmanager' },
        loadChildren: () => import('./task-manager/task-manager.module').then(m => m.TaskManagerModule)
      },
	  {
        path: 'workerscomptransmapping', data: { title: 'workerscomptransmapping' },
        loadChildren: () => import('./workerscomp/workerscomptrans.module').then(m => m.WorkersCompTransModule)
      }
  ]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
