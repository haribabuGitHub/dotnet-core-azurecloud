import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-recordlimitsection',
  templateUrl: './recordlimitsection.component.html',
  styleUrls: ['./recordlimitsection.component.scss']
})
export class RecordlimitsectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
   
  }
  
  onChange = (name, value) => {

    value = parseInt(value);
   if(name==='codeList')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('codeList').setValue(10);
     }
     else{

      this.parentFormGroup.get('codeList').setValue(value);
     }
    

   }
   
    if(name==='resultEnhNot')
   {
     if(value<10 || value>100)
     {
      this.parentFormGroup.get('resultEnhNot').setValue(10);
     }
     else{

      this.parentFormGroup.get('resultEnhNot').setValue(value);
     }
    

   }
     if(name==='resultLkpUp')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('resultLkpUp').setValue(10);
     }
     else{

      this.parentFormGroup.get('resultLkpUp').setValue(value);
     }
    

   }
   
       if(name==='resultPayeeCheckReview')
   {
     if(value<10 || value>150)
     {
      this.parentFormGroup.get('resultPayeeCheckReview').setValue(10);
     }
     else{

      this.parentFormGroup.get('resultPayeeCheckReview').setValue(value);
     }
    

   }
   
         if(name==='paymentHistory')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('paymentHistory').setValue(10);
     }
     else{

      this.parentFormGroup.get('paymentHistory').setValue(value);
     }
    

   }
   
   
            if(name==='diaryList')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('diaryList').setValue(10);
     }
     else{

      this.parentFormGroup.get('diaryList').setValue(value);
     }
    

   }
   
             if(name==='recentAttachmentsConversation')
   {
     if(value<1 || value>5)
     {
      this.parentFormGroup.get('recentAttachmentsConversation').setValue(1);
     }
     else{

      this.parentFormGroup.get('recentAttachmentsConversation').setValue(value);
     }
    

   }
   
        if(name==='recentEvents')
   {
     if(value<10 || value>50)
     {
      this.parentFormGroup.get('recentEvents').setValue(10);
     }
     else{

      this.parentFormGroup.get('recentEvents').setValue(value);
     }
    

   }
   
        if(name==='adjusterTransfer')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('adjusterTransfer').setValue(10);
     }
     else{

      this.parentFormGroup.get('adjusterTransfer').setValue(value);
     }
    

   }
   
       if(name==='recentNotesConversation')
   {
     if(value<1 || value>5)
     {
      this.parentFormGroup.get('recentNotesConversation').setValue(1);
     }
     else{

      this.parentFormGroup.get('recentNotesConversation').setValue(value);
     }
    

   }
   
         if(name==='docList')
   {
     if(value<10 || value>1000)
     {
      this.parentFormGroup.get('docList').setValue(10);
     }
     else{

      this.parentFormGroup.get('docList').setValue(value);
     }
    

   }
   
   if(name==='resultQuickLkpUp')
   {
     if(value<10 || value>10000)
     {
      this.parentFormGroup.get('resultQuickLkpUp').setValue(10);
     }
     else{

      this.parentFormGroup.get('resultQuickLkpUp').setValue(value);
     }
    

   }
  }



}
