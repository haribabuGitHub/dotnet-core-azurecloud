import { Component, OnInit } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';

const gridRequest: IRequest = {
  url: '/RiskmasterAPI/codes/list',
  methodtype: EMethod.POST,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
    .set('view', 'user'),
};

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};


@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss']
})
export class GeneralsystemparameterComponent implements OnInit {
  section: List<any>;
  licenceOptions: List<any>;
  orghLevel: List<any>;
  selectedSectionName = 'claimsetting';
  constructor(private fb: FormBuilder) { }
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  public generalsettingForm: FormGroup = new FormGroup({
    autoSelectPolicyClaim: new FormControl(true),
    defaultEmployementDept: new FormControl(true),
    useCaseMgt: new FormControl(true),
    useGeneralClaim: new FormControl(true),
    useNonOccClaim: new FormControl(true),
    usePropertyClaim: new FormControl(true),
    useVehicleClaim: new FormControl(true),
    useWorkerClaim: new FormControl(true),
    useHealthClaim: new FormControl(true),
    useLifeClaim: new FormControl(true),
    adjPersonInv: new FormControl(true),
    claimantInMDI: new FormControl(true),
    populateClaimDateReportedWithDateOfSystem: new FormControl(true),
    autoPopulateDept: new FormControl(true),
    deptAutoPopulation: new FormControl(true),
    claimantAsPersonInvolved: new FormControl(true),
    autoPopulateClaimDate: new FormControl(true),
    populateClaimDateReported: new FormControl(true),
    dataCollection: new FormControl(-1),
    useDocumentSearch: new FormControl(true),
    canvasDocumentType: new FormControl({ shortCode: 'hima12334', desc: 'hima', id: 2 }),
    smtpMailServer: new FormControl('smtp.mailgun.org'),
    sizeLimitOutlook: new FormControl('10'),
    eventNumberPrefix: new FormControl('10'),
    orgLevelEventCaption: new FormControl('10'),
    yearInEventNumber: new FormControl('10'),
    usePSOSystem: new FormControl('10'),
    eventTypeExcludedPSO: new FormControl({ shortCode: 'event hima12334', desc: 'hima', id: 2 }),
    useSingleUserStrataWare: new FormControl(true),
    useStrataWare: new FormControl(true),
    enableVSS: new FormControl(true),
    useUnitStat: new FormControl(true),
    searchShortCodeAndDesc: new FormControl(true),
    autoNumberVehicleId: new FormControl(true),
    IncPhysEmployeeSearch: new FormControl(true),
    orgLevelTimeZone: new FormControl(0),
    autoPropertyId: new FormControl(true),
    enableMultiAddress: new FormControl(true),
    enableAddModifyAddress: new FormControl(true),
    useMultiBodyPartsInjuryIllnessMapping: new FormControl(true),
    entityLookupTypeHeadMinLength: new FormControl('10'),
    otherLookupTypeHeadMinLength: new FormControl('10'),
    filterEntityByEffectiveDate: new FormControl(true)
  });
  submit = () => {

  }
  ngOnInit() {
    this.section = List<any>([
      // { name: 'amalisetting', title: 'Amali Settings' },
      { name: 'claimsetting', title: 'Claim Settings' },
      { name: 'datacollectionsetting', title: 'Data Collection Settings' },
      { name: 'documentSetting', title: 'Documents Settings' },
      { name: 'emailsetting', title: 'E-Mail Settings' },
      { name: 'notesetting', title: 'Enhanced Notes Settings' },
      { name: 'eventsetting', title: 'Event Settings' },
      { name: 'eventsetting', title: 'Executive Summary settings' },
      { name: 'eventsetting', title: 'Financial History Evaluation Date' },
      { name: 'eventsetting', title: 'General Settings' },
      { name: 'eventsetting', title: 'Maintenance Settings' },
      { name: 'eventsetting', title: 'OFAC  Settings' },
      { name: 'eventsetting', title: 'Security Settings' },
      { name: 'eventsetting', title: 'Third Party Interface Settings' },
      { name: 'eventsetting', title: 'Utilities Settings' },
      { name: 'eventsetting', title: 'Viewpost Settings' },
      { name: 'eventsetting', title: 'Xybion MBR' },
      { name: 'eventsetting', title: 'Utilities Settings' }
    ]);

    this.licenceOptions = List<any>(
      [{ label: 'Off', value: 0 }, { label: 'Evaluation', value: -1 }, { label: 'Licence', value: -2 }]);

    this.orghLevel = List<any>([{ label: 'None', value: 0 }, { label: 'Client', value: 1005 },
    { label: 'Company', value: 1006 },
    { label: 'Operation', value: 1007 }, { label: 'Region', value: 1008 },
    { label: 'Division', value: 1009 }, { label: 'Location', value: 1010 },
    { label: 'Facility', value: 1011 }, { label: 'Department', value: 1012 }]);

    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
  }

  onChange = () => {

  }
}
