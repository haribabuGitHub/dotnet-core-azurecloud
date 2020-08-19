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

  if(value !== '')
  {
	  value = parseInt(value);
  }
    
   if(name==='codeList')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('codeList').setValue(10);
     }
	 else if(value>10000)
	 {
	  this.parentFormGroup.get('codeList').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('codeList').setValue(value);
     }
    

   }
   
    if(name==='resultEnhNot')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('resultEnhNot').setValue(10);
     }
	 else if(value>100)
	 {
	  this.parentFormGroup.get('resultEnhNot').setValue(100);
		 
	 }
     else{

      this.parentFormGroup.get('resultEnhNot').setValue(value);
     }
    

   }
     if(name==='resultLkpUp')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('resultLkpUp').setValue(10);
     }
	  else if(value>10000)
	 {
	  this.parentFormGroup.get('resultLkpUp').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('resultLkpUp').setValue(value);
     }
    

   }
   
       if(name==='resultPayeeCheckReview')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('resultPayeeCheckReview').setValue(10);
     }
	  else if(value>150)
	 {
	  this.parentFormGroup.get('resultPayeeCheckReview').setValue(150);
		 
	 }
     else{

      this.parentFormGroup.get('resultPayeeCheckReview').setValue(value);
     }
    

   }
   
         if(name==='paymentHistory')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('paymentHistory').setValue(10);
     }
	  else if(value>10000)
	 {
	  this.parentFormGroup.get('paymentHistory').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('paymentHistory').setValue(value);
     }
    

   }
   
   
            if(name==='diaryList')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('diaryList').setValue(10);
     }
	  else if(value>10000)
	 {
	  this.parentFormGroup.get('diaryList').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('diaryList').setValue(value);
     }
    

   }
   
             if(name==='recentAttachmentsConversation')
   {
     if(value=='' || value<1)
     {
      this.parentFormGroup.get('recentAttachmentsConversation').setValue(1);
     }
	  else if(value>5)
	 {
	  this.parentFormGroup.get('recentAttachmentsConversation').setValue(5);
		 
	 }
     else{

      this.parentFormGroup.get('recentAttachmentsConversation').setValue(value);
     }
    

   }
   
        if(name==='recentEvents')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('recentEvents').setValue(10);
     }
	  else if(value>50)
	 {
	  this.parentFormGroup.get('recentEvents').setValue(50);
		 
	 }
     else{

      this.parentFormGroup.get('recentEvents').setValue(value);
     }
    

   }
   
        if(name==='adjusterTransfer')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('adjusterTransfer').setValue(10);
     }
	 else if(value>10000)
	 {
	  this.parentFormGroup.get('adjusterTransfer').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('adjusterTransfer').setValue(value);
     }
    

   }
   
       if(name==='recentNotesConversation')
   {
     if(value=='' || value<1)
     {
      this.parentFormGroup.get('recentNotesConversation').setValue(1);
     }
	  else if(value>5)
	 {
	  this.parentFormGroup.get('recentNotesConversation').setValue(5);
		 
	 }
     else{

      this.parentFormGroup.get('recentNotesConversation').setValue(value);
     }
    

   }
   
         if(name==='docList')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('docList').setValue(10);
     }
	 else if(value>10000)
	 {
	  this.parentFormGroup.get('docList').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('docList').setValue(value);
     }
    

   }
   
   if(name==='resultQuickLkpUp')
   {
     if(value=='' || value<10)
     {
      this.parentFormGroup.get('resultQuickLkpUp').setValue(10);
     }
	 else if(value>10000)
	 {
	  this.parentFormGroup.get('resultQuickLkpUp').setValue(10000);
		 
	 }
     else{

      this.parentFormGroup.get('resultQuickLkpUp').setValue(value);
     }
    

   }
  }



}
