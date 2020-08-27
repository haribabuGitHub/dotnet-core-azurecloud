import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-free-text-section',
  templateUrl: './free-text-section.component.html',
  styleUrls: ['./free-text-section.component.scss']
})
export class FreeTextSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  orghLevel: any;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
  }
  
    onChange = (name, value) => {

  if(value !== '')
  {
	  value = parseInt(value);
  }
    
   
     if(value=='' || value<0)
     {
      this.parentFormGroup.get(name).setValue(0);
     }
	 else if(value>800)
	 {
	  this.parentFormGroup.get(name).setValue(800);
		 
	 }
     else{

      this.parentFormGroup.get(name).setValue(value);
     }
    

   
	}

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }
}
