import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OptionsPaymentSectionComponent } from './options-payment-section.component';

describe('OptionsPaymentSectionComponent', () => {
  let component: OptionsPaymentSectionComponent;
  let fixture: ComponentFixture<OptionsPaymentSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OptionsPaymentSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OptionsPaymentSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
