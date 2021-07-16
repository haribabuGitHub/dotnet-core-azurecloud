import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimOptionsSectionComponent } from './claim-options-section.component';

describe('ClaimOptionsSectionComponent', () => {
  let component: ClaimOptionsSectionComponent;
  let fixture: ComponentFixture<ClaimOptionsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClaimOptionsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimOptionsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
