import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { StratawareSectionComponent } from './strataware-section.component';

describe('StratawareSectionComponent', () => {
  let component: StratawareSectionComponent;
  let fixture: ComponentFixture<StratawareSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ StratawareSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(StratawareSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
