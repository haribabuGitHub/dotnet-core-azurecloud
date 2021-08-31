import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DiaryutilitiesComponent } from './diaryutilities.component';

describe('DiaryutilitiesComponent', () => {
  let component: DiaryutilitiesComponent;
  let fixture: ComponentFixture<DiaryutilitiesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DiaryutilitiesComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DiaryutilitiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
