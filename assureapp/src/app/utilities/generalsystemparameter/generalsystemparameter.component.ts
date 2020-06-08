import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { GeneralsystemparameterService } from './helper.service';



@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss'],
  providers: [GeneralsystemparameterService]
})
export class GeneralsystemparameterComponent implements OnInit {
  loadSpinner = false;
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  xybionBankOptions: List<any>;
  bankOptions: List<any>;
  rateOrgLevel: List<any>;
  selectedSectionName = 'claimsetting';
  visible = false;

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;
  public generalsettingForm: FormGroup;


  constructor(private fb: FormBuilder, private helper: GeneralsystemparameterService) { }

  submit = () => {
    const setting = this.generalsettingForm.getRawValue();
    this.helper.save(setting).subscribe((response) => {

    })
  }

  ngOnInit() {
    this.bindControlOptions();
    this.generalsettingForm = this.helper.createFormBuilder();

    this.helper.getSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
      this.bindControl();
    });

    this.visible = true;
  }
  bindControl() {

  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
  }

  onChange = () => {

  }

  bindControlOptions = () => {
    this.systemSectionList = this.helper.getsystemSectionList();
    this.employeeSectionList = this.helper.getemployeeSectionList();
    this.diaryTextSectionList = this.helper.getdDiaryTextSectionList();
    this.assureClaimModuleSectionList = this.helper.getclaimModuleSectionList();
    this.thirdPartySectionList = this.helper.getThidPartySectionList();
  }
}
