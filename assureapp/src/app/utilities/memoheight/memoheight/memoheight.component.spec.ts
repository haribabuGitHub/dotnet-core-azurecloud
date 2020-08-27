import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MemoheightComponent } from './memoheight.component';

describe('MemoheightComponent', () => {
  let component: MemoheightComponent;
  let fixture: ComponentFixture<MemoheightComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [MemoheightComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MemoheightComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
