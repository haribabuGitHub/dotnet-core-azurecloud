import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { BankAccountSectionComponent } from './bank-account-section.component';

describe('BankAccountSectionComponent', () => {
  let component: BankAccountSectionComponent;
  let fixture: ComponentFixture<BankAccountSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ BankAccountSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(BankAccountSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
