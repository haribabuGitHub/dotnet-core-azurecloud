import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-document-section',
  templateUrl: './document-section.component.html',
  styleUrls: ['./document-section.component.scss']
})
export class DocumentSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useDocumentSearch').value) {
      this.parentFormGroup.get('elasticSearchFileReIndexLimit').enable();
      this.parentFormGroup.get('elasticSearchURL').enable();
      this.parentFormGroup.get('elasticSearchUser').enable();
      this.parentFormGroup.get('elasticSearchPWD').enable();
      this.parentFormGroup.get('elasticIndexName').enable();
      this.parentFormGroup.get('elasticSearchLimit').enable();
      this.parentFormGroup.get('elasticSearchAPI').enable();
      this.parentFormGroup.get('elasticSearchFileSize').enable();
      this.parentFormGroup.get('elasticSearchAllowOCR').enable();
      this.parentFormGroup.get('elasticSearchTikaNonOCRUrl').enable();
      this.parentFormGroup.get('elasticSearchFileUpdateLimit').enable();
    } else{
      this.parentFormGroup.get('elasticSearchFileReIndexLimit').disable();
      this.parentFormGroup.get('elasticSearchURL').disable();
      this.parentFormGroup.get('elasticSearchUser').disable();
      this.parentFormGroup.get('elasticSearchPWD').disable();
      this.parentFormGroup.get('elasticIndexName').disable();
      this.parentFormGroup.get('elasticSearchLimit').disable();
      this.parentFormGroup.get('elasticSearchAPI').disable();
      this.parentFormGroup.get('elasticSearchFileSize').disable();
      this.parentFormGroup.get('elasticSearchAllowOCR').disable();
      this.parentFormGroup.get('elasticSearchTikaNonOCRUrl').disable();
      this.parentFormGroup.get('elasticSearchFileUpdateLimit').disable();
      this.parentFormGroup.get('elasticSearchTikaOCRUrl').disable();
    }

    if (this.parentFormGroup.get('elasticSearchAllowOCR').value) {
      this.parentFormGroup.get('elasticSearchTikaOCRUrl').enable();
    }else{
      this.parentFormGroup.get('elasticSearchTikaOCRUrl').disable();
    }

    this.parentFormGroup.get('useDocumentSearch').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useDocumentSearch';
        this.label = this.resources.lblUseDocSearch.description;
        this.parentFormGroup.get('elasticSearchFileReIndexLimit').enable();
        this.parentFormGroup.get('elasticSearchURL').enable();
        this.parentFormGroup.get('elasticSearchUser').enable();
        this.parentFormGroup.get('elasticSearchPWD').enable();
        this.parentFormGroup.get('elasticIndexName').enable();
        this.parentFormGroup.get('elasticSearchLimit').enable();
        this.parentFormGroup.get('elasticSearchAPI').enable();
        this.parentFormGroup.get('elasticSearchFileSize').enable();
        this.parentFormGroup.get('elasticSearchAllowOCR').enable();
        this.parentFormGroup.get('elasticSearchTikaNonOCRUrl').enable();
        this.parentFormGroup.get('elasticSearchFileUpdateLimit').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('elasticSearchFileReIndexLimit').disable();
        this.parentFormGroup.get('elasticSearchURL').disable();
        this.parentFormGroup.get('elasticSearchUser').disable();
        this.parentFormGroup.get('elasticSearchPWD').disable();
        this.parentFormGroup.get('elasticIndexName').disable();
        this.parentFormGroup.get('elasticSearchLimit').disable();
        this.parentFormGroup.get('elasticSearchAPI').disable();
        this.parentFormGroup.get('elasticSearchFileSize').disable();
        this.parentFormGroup.get('elasticSearchAllowOCR').disable();
        this.parentFormGroup.get('elasticSearchTikaNonOCRUrl').disable();
        this.parentFormGroup.get('elasticSearchTikaOCRUrl').disable();
        this.parentFormGroup.get('elasticSearchFileUpdateLimit').disable();

        this.parentFormGroup.get('elasticSearchFileReIndexLimit').setValue(0);
        this.parentFormGroup.get('elasticSearchURL').setValue('');
        this.parentFormGroup.get('elasticSearchUser').setValue('');
        this.parentFormGroup.get('elasticSearchPWD').setValue('');
        this.parentFormGroup.get('elasticIndexName').setValue('');
        this.parentFormGroup.get('elasticSearchLimit').setValue(0);
        this.parentFormGroup.get('elasticSearchAPI').setValue('');
        this.parentFormGroup.get('elasticSearchFileSize').setValue(0);
        this.parentFormGroup.get('elasticSearchAllowOCR').setValue(false);
        this.parentFormGroup.get('elasticSearchTikaNonOCRUrl').setValue('');
        this.parentFormGroup.get('elasticSearchTikaOCRUrl').setValue('');
        this.parentFormGroup.get('elasticSearchFileUpdateLimit').setValue(0);
      }
    });

    this.parentFormGroup.get('elasticSearchAllowOCR').valueChanges.subscribe((val) => {
      if(val){
        this.parentFormGroup.get('elasticSearchTikaOCRUrl').enable();
      }else{
        this.parentFormGroup.get('elasticSearchTikaOCRUrl').disable();
      }
    });
  }

  onChange = (name, value) => {
    if(value !== '')
    {
      value = parseInt(value);
    }
    if(name==='elasticSearchFileReIndexLimit')
    {
      if(value=='' || value<1)
      {
       this.parentFormGroup.get('elasticSearchFileReIndexLimit').setValue(1);
      }
    else if(value>100)
    {
     this.parentFormGroup.get('elasticSearchFileReIndexLimit').setValue(100);
      
    }
      else{
 
       this.parentFormGroup.get('elasticSearchFileReIndexLimit').setValue(value);
      }
    }
    if(name==='elasticSearchLimit')
    {
      if(value=='' || value<10)
      {
       this.parentFormGroup.get('elasticSearchLimit').setValue(10);
      }
    else if(value>10000)
    {
     this.parentFormGroup.get('elasticSearchLimit').setValue(10000);
      
    }
      else{
 
       this.parentFormGroup.get('elasticSearchLimit').setValue(value);
      }
    }
    if(name==='elasticSearchFileSize')
    {
      if(value=='' || value<1)
      {
       this.parentFormGroup.get('elasticSearchFileSize').setValue(1);
      }
    else if(value>35)
    {
     this.parentFormGroup.get('elasticSearchFileSize').setValue(35);
      
    }
      else{
 
       this.parentFormGroup.get('elasticSearchFileSize').setValue(value);
      }
    }
    if(name==='elasticSearchFileUpdateLimit')
    {
      if(value=='' || value<1)
      {
       this.parentFormGroup.get('elasticSearchFileUpdateLimit').setValue(1);
      }
    else if(value>100)
    {
     this.parentFormGroup.get('elasticSearchFileUpdateLimit').setValue(100);
      
    }
      else{
 
       this.parentFormGroup.get('elasticSearchFileUpdateLimit').setValue(value);
      }
    }
  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }
}
