import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy }from '@angular/core';
import { FormGroup, Validators } from '@angular/forms';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

enum Tab {
  SharedPath ="SHAREDPATH",
  SFTP="SFTP",
  S3="S3AWS",
}

@Component({
  selector: 'app-import-tool',
  templateUrl: './import-tool.component.html',
  styleUrls: ['./import-tool.component.scss']
})
export class ImportToolComponent implements OnInit,OnChanges, OnDestroy {

  @ViewChild('lbl_enableImportTool', {static: true}) enableImportTool: any;
  @ViewChild('lbl_enableExtractTool', {static: true}) enableExtractTool: any;
  @ViewChild('lbl_importToolFileLocSelection', {static: false})
  importToolFileLocSelection: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: { description: string, type: string } };
  @Input() onLoad: boolean;
  tabList = Tab;
  fileLocation : string;
  getImportTool:  Subject<boolean> = new Subject();
  getExtractTool:  Subject<boolean> = new Subject();
  getImportToolFileLocation: Subject<boolean> = new Subject();
  importToolFileLocationList: List<any>;
  checkedImport : any;
  s3Fields:string[]=['importExtractToolFilepath','importExtractToolBucketName','importExtractToolRegion'];
  stagingFields:string[]=['importToolStagingDatabase','importToolStagingConnectionStr'];

  constructor(private helper: GeneralsystemparameterService) { }
  ngOnInit() {
    if (this.parentFormGroup.get('enableImportTool').value) {
      if (this.parentFormGroup.get('enableExtractTool').value) {
        this.enableDisableControls(this.stagingFields,true); 
      }
      this.enableDisableControls(this.stagingFields,true);
    }
    else{
      this.enableDisableControls(this.s3Fields,true);
      this.enableDisableControls(this.stagingFields,false);
    }
    this.parentFormGroup.get('enableImportTool').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != this.tabList.S3);
        this.enableDisableControls(this.stagingFields,true);
        this.setStagingValidations(true);
      }
       else {
        this.setStagingValidations(false);
        if (this.parentFormGroup.get('enableExtractTool').value){
          this.importToolFileLocationList = this.helper.importToolFileLocationOption;        
          this.enableImportTool.infoHide();
          this.enableDisableControls(this.s3Fields,true);
          this.enableDisableControls(this.stagingFields,false);
        }
      }
    });
    if (this.parentFormGroup.get('enableExtractTool').value) {
      if (this.parentFormGroup.get('enableImportTool').value) {
        this.enableDisableControls(this.stagingFields,true);
      }    
      this.enableDisableControls(this.s3Fields,true);
      this.enableDisableControls(this.stagingFields,false);
    }
    else {    
      this.enableDisableControls(this.stagingFields,true);
    }
    this.parentFormGroup.get('enableExtractTool').valueChanges.pipe(takeUntil(this.getExtractTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.helper.importToolFileLocationOption;  
        this.checkedImport = this.parentFormGroup.get('enableImportTool').value;
        if (this.checkedImport ==true) {
          this.setStagingValidations(true);
          this.enableDisableControls(this.stagingFields,true);
          this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != this.tabList.S3);
        }
        else{
          this.enableDisableControls(this.s3Fields,true);
          this.enableDisableControls(this.stagingFields,false);
        }      
       } 
       else {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != this.tabList.S3); 
        this.enableDisableControls(this.stagingFields,true);
        this.setS3Validations(false);
      }
    });
    this.updateImportToolFileLocation(this.parentFormGroup.get('importToolFileLocSelection').value);
    this.parentFormGroup.get('importToolFileLocSelection').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      this.updateImportToolFileLocation(val);
    });   
  }
  updateImportToolFileLocation(val){
    if (val == this.tabList.SharedPath) {
      this.fileLocation = this.tabList.SharedPath;
       this.setS3Validations(false);
     }
     else if (val == this.tabList.SFTP) {
      this.fileLocation = this.tabList.SFTP;
      this.setS3Validations(false);
    }
    else if (val == this.tabList.S3) {
      this.fileLocation = this.tabList.S3;
      this.setS3Validations(true);
    }     
    else {
      this.setS3Validations(false);
    }
  }
  enableDisableControls(enableControls, enable){
    enableControls.forEach(element => {
    if(enable)
    this.parentFormGroup.get(element).enable();
    else
    this.parentFormGroup.get(element).disable();
    });    
  }
  setStagingValidations(validationRequired){
    this.stagingFields.forEach(element => {
      if(validationRequired){
        this.parentFormGroup.get(element).setValidators([Validators.required]);
        this.parentFormGroup.get(element).updateValueAndValidity();
      }
      else{
        this.parentFormGroup.get(element).setValidators([]);
        this.parentFormGroup.get(element).updateValueAndValidity();
      }
    });
  }
  setS3Validations(validationRequired){
    this.s3Fields.forEach(element => {
      if(validationRequired){
        this.parentFormGroup.get(element).setValidators([Validators.required]);
        this.parentFormGroup.get(element).updateValueAndValidity();
      }
      else{
        this.parentFormGroup.get(element).setValidators([]);
        this.parentFormGroup.get(element).updateValueAndValidity();
      }
    });
  }
  ngOnDestroy(): void{
    this.getImportTool.next();
    this.getImportTool.complete();
    this.getExtractTool.next();
    this.getExtractTool.complete();
    this.getImportToolFileLocation.next();
    this.getImportToolFileLocation.complete();
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.importToolFileLocationList = this.helper.importToolFileLocationOption;
    }
  }
  onChange(event, type) {
  }
}

