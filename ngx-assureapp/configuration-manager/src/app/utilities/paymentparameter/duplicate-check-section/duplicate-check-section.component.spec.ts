import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DuplicateCheckSectionComponent } from './duplicate-check-section.component';

describe('DuplicateCheckSectionComponent', () => {
  let component: DuplicateCheckSectionComponent;
  let fixture: ComponentFixture<DuplicateCheckSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DuplicateCheckSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DuplicateCheckSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
