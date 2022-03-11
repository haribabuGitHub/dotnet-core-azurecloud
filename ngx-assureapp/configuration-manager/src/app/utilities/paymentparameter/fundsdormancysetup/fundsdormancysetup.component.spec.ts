import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FundsDormancySetupComponent } from './fundsdormancysetup.component';

describe('FundsdormancysetupComponent', () => {
  let component: FundsDormancySetupComponent;
  let fixture: ComponentFixture<FundsDormancySetupComponent >;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [FundsDormancySetupComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FundsDormancySetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});