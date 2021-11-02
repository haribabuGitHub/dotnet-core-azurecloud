import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy }
 from '@angular/core';
import { FormGroup } from '@angular/forms';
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

  constructor(private helper: GeneralsystemparameterService) {

   }

  ngOnInit() {
    if (this.parentFormGroup.get('useImportTool').value) {
      if (this.parentFormGroup.get('useExtractTool').value) {
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();
      }
      this.parentFormGroup.get('importToolStagingDatabase').enable();
      this.parentFormGroup.get('importToolStagingConnectionStr').enable();  
      this.parentFormGroup.get('importToolServer').enable();
      this.parentFormGroup.get('importToolUserId').enable();
      this.parentFormGroup.get('importToolPassword').enable();
      this.parentFormGroup.get('importToolFolder').enable();
      this.parentFormGroup.get('importToolStagingDatabase').enable();
      this.parentFormGroup.get('importToolSharedLocation').enable();   
    }
    else{
      this.parentFormGroup.get('importToolStagingDatabase').disable();
      this.parentFormGroup.get('importToolStagingConnectionStr').disable(); 
      this.parentFormGroup.get('importExtractToolFilepath').enable();
      this.parentFormGroup.get('importExtractToolBucketName').enable();
      this.parentFormGroup.get('importExtractToolAccesKey').enable(); 
      this.parentFormGroup.get('importExtractToolSecretKey').enable();
      this.parentFormGroup.get('importExtractToolRegion').enable();
    }
    this.parentFormGroup.get('useImportTool').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2');
        if (this.parentFormGroup.get('useExtractTool').value) {
          this.parentFormGroup.get('importToolStagingDatabase').enable();
          this.parentFormGroup.get('importToolStagingConnectionStr').enable();   
        }
        else{
          this.parentFormGroup.get('importToolStagingDatabase').enable();
          this.parentFormGroup.get('importToolStagingConnectionStr').enable();  
        }
      }
       else {
        if (this.parentFormGroup.get('useExtractTool').value){
          this.importToolFileLocationList = this.helper.importToolFileLocationOption;        
          this.useImportTool.infoHide();
          this.parentFormGroup.get('importToolStagingDatabase').disable();
          this.parentFormGroup.get('importToolStagingConnectionStr').disable(); 
          this.parentFormGroup.get('importExtractToolFilepath').enable();
          this.parentFormGroup.get('importExtractToolBucketName').enable();
          this.parentFormGroup.get('importExtractToolAccesKey').enable(); 
          this.parentFormGroup.get('importExtractToolSecretKey').enable();
          this.parentFormGroup.get('importExtractToolRegion').enable();
        }
      }
    });

    if (this.parentFormGroup.get('useExtractTool').value) {
      if (this.parentFormGroup.get('useImportTool').value) {
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();
      }
      this.parentFormGroup.get('importToolStagingDatabase').disable();
      this.parentFormGroup.get('importToolStagingConnectionStr').disable(); 
      this.parentFormGroup.get('importExtractToolFilepath').enable();
      this.parentFormGroup.get('importExtractToolBucketName').enable();
      this.parentFormGroup.get('importExtractToolAccesKey').enable(); 
      this.parentFormGroup.get('importExtractToolSecretKey').enable();
      this.parentFormGroup.get('importExtractToolRegion').enable();
    }

    else {
      this.parentFormGroup.get('importToolStagingDatabase').enable();
      this.parentFormGroup.get('importToolStagingConnectionStr').enable();  
      
    }
    this.parentFormGroup.get('useExtractTool').valueChanges.pipe(takeUntil(this.getExtractTool)).subscribe((val) => {
      if (val) {
        this.importToolFileLocationList = this.helper.importToolFileLocationOption;  
        this.checkedImport = this.parentFormGroup.get('useImportTool').value;
        if (this.checkedImport ==true) {
          this.parentFormGroup.get('importToolStagingDatabase').enable();
          this.parentFormGroup.get('importToolStagingConnectionStr').enable();
          this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2');
        }
        else{
          this.parentFormGroup.get('importExtractToolFilepath').enable();
          this.parentFormGroup.get('importExtractToolBucketName').enable();
          this.parentFormGroup.get('importExtractToolAccesKey').enable(); 
          this.parentFormGroup.get('importExtractToolSecretKey').enable();
          this.parentFormGroup.get('importExtractToolRegion').enable();
          this.parentFormGroup.get('importToolStagingDatabase').disable();
          this.parentFormGroup.get('importToolStagingConnectionStr').disable();
        }
       
       } 
       else {
        this.importToolFileLocationList = this.importToolFileLocationList.filter(x => x.value != '2');
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();      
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
       }else if (val == 1) {
        this.isSFTPLocation = true;
        this.isS3Location = false;
        this.isSharedLocation = false;
      }else if (val == 2) {
        this.isSFTPLocation = false;
        this.isS3Location = true;
        this.isSharedLocation = false;
      }     
      else {
        this.isSFTPLocation = false;
        this.isSharedLocation = false;
        this.isS3Location = false;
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

