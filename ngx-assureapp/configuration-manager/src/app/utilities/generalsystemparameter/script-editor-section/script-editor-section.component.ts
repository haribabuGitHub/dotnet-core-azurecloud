import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-script-editor-section',
  templateUrl: './script-editor-section.component.html',
  styleUrls: ['./script-editor-section.component.scss']
})
export class ScriptEditorSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  label = '';
  getUseScriptEditor: Subject<boolean> = new Subject();
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('useScriptEditor').valueChanges.pipe(takeUntil(this.getUseScriptEditor)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useScriptEditor';
        this.label = this.resources.lblUseScriptEditor.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }

ngOnDestroy(): void{
  this.getUseScriptEditor.next();
  this.getUseScriptEditor.complete();
}
  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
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
