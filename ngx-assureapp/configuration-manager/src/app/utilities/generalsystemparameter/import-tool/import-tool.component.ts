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
    this.parentFormGroup.get('useImportTool').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();      
       } 
       else {
        this.parentFormGroup.get('importToolStagingDatabase').disable();
        this.parentFormGroup.get('importToolStagingConnectionStr').disable();
      }
    });

    if (this.parentFormGroup.get('useExtractTool').value) {
      if (this.parentFormGroup.get('useImportTool').value) {
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();
      }
      this.parentFormGroup.get('importToolStagingDatabase').disable();
      this.parentFormGroup.get('importToolStagingConnectionStr').disable(); 
    }

    else {
      this.parentFormGroup.get('importToolStagingDatabase').enable();
      this.parentFormGroup.get('importToolStagingConnectionStr').enable();  
      
    }
    this.parentFormGroup.get('useExtractTool').valueChanges.pipe(takeUntil(this.getExtractTool)).subscribe((val) => {
      if (val) {
        this.checkedImport = this.parentFormGroup.get('useImportTool').value;
        if (this.checkedImport ==true) {
          this.parentFormGroup.get('importToolStagingDatabase').enable();
          this.parentFormGroup.get('importToolStagingConnectionStr').enable();
        }
        else{
          this.parentFormGroup.get('importToolStagingDatabase').disable();
          this.parentFormGroup.get('importToolStagingConnectionStr').disable();
        }
       
       } 
       else {
        this.parentFormGroup.get('importToolStagingDatabase').enable();
        this.parentFormGroup.get('importToolStagingConnectionStr').enable();      
      }
    });

    if (this.parentFormGroup.get('importToolFileLocSelection').value ==0) {
      this.isSharedLocation = true;
      this.isSFTPLocation = false;
    }  else if(this.parentFormGroup.get('importToolFileLocSelection').value ==1){
      this.isSharedLocation = false;
      this.isSFTPLocation = true;
    } else{
      this.isSFTPLocation = false;
      this.isSharedLocation = false;
    }
    this.parentFormGroup.get('importToolFileLocSelection').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
       if (val ==0) {
         this.importToolFileLocSelection.infoShow();
         this.isSFTPLocation = false;
         this.isSharedLocation = true;
       }else if (val == 1) {
        this.importToolFileLocSelection.infoShow();
        this.isSFTPLocation = true;
        this.isSharedLocation = false;
      } else {
        this.importToolFileLocSelection.infoHide();
        this.isSFTPLocation = false;
        this.isSharedLocation = false;
      }
    });
    this.parentFormGroup.get('useImportTool').valueChanges.pipe(takeUntil(this.getImportTool)).subscribe((val) => {
      if (val) {
        this.useImportTool.infoShow();
        if (this.parentFormGroup.get('useExtractTool').value) {
          this.parentFormGroup.get('importToolStagingDatabase').enable();
          this.parentFormGroup.get('importToolStagingConnectionStr').enable();
        }

      } else {
        this.useImportTool.infoHide();
      }
    });
    this.parentFormGroup.get('useExtractTool').valueChanges.pipe(takeUntil(this.getExtractTool)).subscribe((val) => {
      if (val) {
        this.useExtractTool.infoShow();

      } else {
        this.useExtractTool.infoHide();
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

