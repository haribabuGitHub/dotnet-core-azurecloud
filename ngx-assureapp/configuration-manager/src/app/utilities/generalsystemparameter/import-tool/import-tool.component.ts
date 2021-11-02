import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy }
 from '@angular/core';
import { FormGroup, Validators } from '@angular/forms';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-import-tool',
  templateUrl: './import-tool.component.html',
  styleUrls: ['./import-tool.component.scss']
})
export class ImportToolComponent implements OnInit,OnChanges, OnDestroy {

  @ViewChild('lbl_useImportTool', {static: true}) useImportTool: any;
  @ViewChild('lbl_useExtractTool', {static: true}) useExtractTool: any;
  @ViewChild('lbl_importToolFileLocSelection', {static: false})
  importToolFileLocSelection: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: { description: string, type: string } };
  @Input() onLoad: boolean;

  getImportTool:  Subject<boolean> = new Subject();
  getExtractTool:  Subject<boolean> = new Subject();
  getImportToolFileLocation: Subject<boolean> = new Subject();
  importToolFileLocationList: List<any>;
  isSFTPLocation = false;
  isSharedLocation = false;
  isS3Location = false;
  checkedImport : any;
  s3LocationArray:string[]=['importExtractToolFilepath','importExtractToolBucketName','importExtractToolAccesKey','importExtractToolSecretKey','importExtractToolRegion'];
  stagingArray:string[]=['importToolStagingDatabase','importToolStagingConnectionStr'];
  constructor(private helper: GeneralsystemparameterService) {

   }

  ngOnInit() {
    if (this.parentFormGroup.get('useImportTool').value) {
      if (this.parentFormGroup.get('useExtractTool').value) {
        this.enableDisableControls(this.stagingArray,true); 
      }
      this.enableDisableControls(this.stagingArray,true);
    }
    else{
      this.enableDisableControls(this.stagingArray,false);
      this.enableDisableControls(this.s3LocationArray,true);
    }
    this.parentFormGroup.get('useImportTool').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2');
        if (this.parentFormGroup.get('useExtractTool').value) { 
          this.enableDisableControls(this.stagingArray,true);
        }
        else{ 
          this.enableDisableControls(this.stagingArray,true);        
        }
      }
       else {
        if (this.parentFormGroup.get('useExtractTool').value){
          this.importToolFileLocationList = this.helper.importToolFileLocationOption;        
          this.useImportTool.infoHide();
          this.enableDisableControls(this.stagingArray,false);
          this.enableDisableControls(this.s3LocationArray,true);
        }
      }
    });
    if (this.parentFormGroup.get('useExtractTool').value) {
      if (this.parentFormGroup.get('useImportTool').value) {
        this.enableDisableControls(this.stagingArray,true);
      }    
      this.enableDisableControls(this.stagingArray,false);
      this.enableDisableControls(this.s3LocationArray,true);
    }
    else {    
      this.enableDisableControls(this.stagingArray,true);
    }
    this.parentFormGroup.get('useExtractTool').valueChanges.pipe(takeUntil(this.getExtractTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.helper.importToolFileLocationOption;  
        this.checkedImport = this.parentFormGroup.get('useImportTool').value;
        if (this.checkedImport ==true) {
          this.enableDisableControls(this.stagingArray,true);
          this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2');
        }
        else{
          this.enableDisableControls(this.stagingArray,false);
          this.enableDisableControls(this.s3LocationArray,true);
        }      
       } 
       else {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2'); 
        this.enableDisableControls(this.stagingArray,true);
      }
    });

    if (this.parentFormGroup.get('importToolFileLocSelection').value ==0) {
      this.isSharedLocation = true;
      this.isSFTPLocation = false;
      this.isS3Location = false;
    }  else if(this.parentFormGroup.get('importToolFileLocSelection').value ==1){
      this.isSharedLocation = false;
      this.isSFTPLocation = true;
      this.isS3Location = false;
    } else if(this.parentFormGroup.get('importToolFileLocSelection').value ==2){
      this.isSFTPLocation = false;
      this.isSharedLocation = false;
      this.isS3Location = true;
    }
    else {
      this.isSharedLocation = false;
      this.isSFTPLocation = false;
      this.isS3Location = false;
    }
    this.parentFormGroup.get('importToolFileLocSelection').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
       if (val ==0) {
         this.isSFTPLocation = false;
         this.isS3Location = false;
         this.isSharedLocation = true;
         this.setS3Validations(false);
       }else if (val == 1) {
        this.isSFTPLocation = true;
        this.isS3Location = false;
        this.isSharedLocation = false;
        this.setS3Validations(false);
      }else if (val == 2) {
        this.isSFTPLocation = false;
        this.isS3Location = true;
        this.isSharedLocation = false;
        this.setS3Validations(true);
      }     
      else {
        this.isSFTPLocation = false;
        this.isSharedLocation = false;
        this.isS3Location = false;
      }
    });   
  }
  enableDisableControls(arrayControls, enable){
    arrayControls.forEach(element => {
    if(enable)
    this.parentFormGroup.get(element).enable();
    else
    this.parentFormGroup.get(element).disable();
    });    
  }
  setS3Validations(validationRequired){
    this.s3LocationArray.forEach(element => {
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

