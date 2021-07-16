import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LssSectionComponent } from './lss-section.component';

describe('LssSectionComponent', () => {
  let component: LssSectionComponent;
  let fixture: ComponentFixture<LssSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LssSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LssSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
